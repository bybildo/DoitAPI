using Application.DTOs.Cards.Responses;
using Application.DTOs.External.QuizletExport;
using Domain.Exceptions;
using Microsoft.Playwright;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Infrastructure.Services;

public class QuizletService : IQuizletService
{
    private static string GetSetId(string url)
    {
        if (url.Contains("autosaved", StringComparison.OrdinalIgnoreCase))
        {
            throw new InfrastructurePublicException("This is a draft. You must publish the lesson to export.");
        }

        string pattern = @"quizlet\.com/(?:[a-z-]+/)?(\d+)";
        Match match = Regex.Match(url, pattern, RegexOptions.IgnoreCase);

        if (match.Success)
        {
            return match.Groups[1].Value;
        }

        throw new InfrastructurePublicException("Invalid link: Quizlet module ID not found");
    }

    public async Task<List<CardResponse>?> ExportCardFromQuizlet(QuizletExportRequest request, CancellationToken cancellationToken)
    {
        var setId = GetSetId(request.QuizletPath);
        var quizletUrl = $"https://quizlet.com/{setId}/flashcards";
        using var playwright = await Playwright.CreateAsync();

        await using var browser = await playwright.Chromium.LaunchAsync(new()
        {
            Headless = false,
            Args = new[]
            {
                "--window-position=-32000,-32000",
                "--start-minimized",
                "--disable-blink-features=AutomationControlled",
                "--no-sandbox",
                "--disable-setuid-sandbox"
            }
        });

        var page = await browser.NewPageAsync();

        page.SetDefaultTimeout(10000);

        await page.GotoAsync(quizletUrl, new()
        {
            WaitUntil = WaitUntilState.DOMContentLoaded
        });

        Console.WriteLine($"URL: {page.Url}");
        Console.WriteLine($"Title: {await page.TitleAsync()}");

        string nextDataJson;
        try
        {
            var scriptLocator = page.Locator("#__NEXT_DATA__");
            await scriptLocator.WaitForAsync(new() { State = WaitForSelectorState.Attached, Timeout = 15000 });

            nextDataJson = await scriptLocator.InnerHTMLAsync();
        }
        catch (TimeoutException)
        {
            throw new InfrastructurePublicException("Quizlet did not allow copying the lesson");
        }

        var nextData = JsonNode.Parse(nextDataJson)!;
        var pageProps = nextData["props"]?["pageProps"];

        var errorCodeNode = pageProps?["errorCode"];
        if (errorCodeNode != null)
        {
            var errorCode = errorCodeNode.GetValue<int>();

            if (errorCode == 403)
                throw new InfrastructurePublicException("This module is protected by the author. You can only export public lessons.");

            if (errorCode == 404)
                throw new InfrastructurePublicException("Module not found. Check the link is correct.");
        }

        var reduxString = pageProps?["dehydratedReduxStateKey"]?.GetValue<string>();

        if (reduxString == null)
            throw new InternalServerException("dehydratedReduxStateKey not found");

        var redux = JsonNode.Parse(reduxString)!;

        var items = redux["studyModesCommon"]?["studiableData"]?["studiableItems"]?.AsArray();

        if (items == null)
            throw new InternalServerException("studiableItems not found");

        var cards = new List<CardResponse>();

        for (int index = 0; index < items.Count; index++)
        {
            var sides = items[index]!["cardSides"]!.AsArray();

            var word = sides.First(x => x!["label"]!.GetValue<string>() == "word");
            var definition = sides.First(x => x!["label"]!.GetValue<string>() == "definition");

            cards.Add(new CardResponse
            {
                Id = index,
                Term = word["media"]![0]!["plainText"]!.GetValue<string>(),
                Definition = definition["media"]![0]!["plainText"]!.GetValue<string>()
            });
        }

        return cards;
    }
}