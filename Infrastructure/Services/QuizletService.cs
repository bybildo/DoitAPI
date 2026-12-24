using Application.DTOs.Cards.Responses;
using Application.DTOs.External.QuizletExport;
using Domain.Exceptions;
using Microsoft.Playwright;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Infrastructure.Services;

public class QuizletService : IQuizletService
{
    private static readonly string ProfileDir = Path.Combine(Path.GetTempPath(), "playwright_quizlet_profile");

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

        await using var context = await playwright.Chromium.LaunchPersistentContextAsync(ProfileDir, new BrowserTypeLaunchPersistentContextOptions
        {
            Channel = "chrome",
            Headless = false,
            ViewportSize = new ViewportSize { Width = 1366, Height = 768 },
            Locale = "en-US",
            TimezoneId = "Europe/Kyiv",
            IgnoreDefaultArgs = new[] { "--enable-automation" },
            Args = new[]
    {
        "--disable-blink-features=AutomationControlled",
        "--no-sandbox",
        "--disable-setuid-sandbox",
        "--window-size=1366,768",
        "--window-position=-32000,-32000"
    }
        });

        await context.AddInitScriptAsync("""
            Object.defineProperty(navigator, 'webdriver', { get: () => undefined });
            window.chrome = { runtime: {} };
        """);

        var page = context.Pages.FirstOrDefault() ?? await context.NewPageAsync();
        page.SetDefaultTimeout(15000);

        await page.GotoAsync(quizletUrl, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded
        });

        await page.Mouse.MoveAsync(300, 400);
        await page.WaitForTimeoutAsync(500);
        await page.Mouse.MoveAsync(520, 310);

        string nextDataJson;
        try
        {
            var scriptLocator = page.Locator("#__NEXT_DATA__");
            await scriptLocator.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Attached,
                Timeout = 15000
            });

            nextDataJson = await scriptLocator.InnerHTMLAsync();
        }
        catch (TimeoutException)
        {
            var title = await page.TitleAsync();
            if (title.Contains("Access to this page has been denied", StringComparison.OrdinalIgnoreCase))
            {
                throw new InfrastructurePublicException("Quizlet blocked automated access (anti-bot check). Try again later.");
            }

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