using Application.Interfaces.External;

namespace Application.Services.DocumentTextExtractors
{
    public class PlainTextExtractor : IDocumentTextExtractor
    {
        public string[] SupportedExtensions => new[] { ".txt", ".md", ".csv", ".json", ".xml", ".html" };

        public async Task<string> ExtractTextAsync(Stream fileStream, string extension, CancellationToken ct)
        {
            using var reader = new StreamReader(fileStream);
            return await reader.ReadToEndAsync(ct);
        }
    }
}
