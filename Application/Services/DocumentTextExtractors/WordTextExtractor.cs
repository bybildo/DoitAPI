using Application.Interfaces.External;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Text;

namespace Application.Services.DocumentTextExtractors
{
    public class WordTextExtractor : IDocumentTextExtractor
    {
        public string[] SupportedExtensions => new[] { ".docx" };

        public async Task<string> ExtractTextAsync(Stream fileStream, string extension, CancellationToken ct)
        {
            return await Task.Run(() =>
            {
                using var wordDocument = WordprocessingDocument.Open(fileStream, false);
                var body = wordDocument.MainDocumentPart?.Document?.Body;

                if (body == null) return string.Empty;

                var sb = new StringBuilder();

                foreach (var paragraph in body.Elements<Paragraph>())
                {
                    ct.ThrowIfCancellationRequested();

                    var text = paragraph.InnerText;
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        sb.AppendLine(text);
                    }
                }

                return sb.ToString();
            }, ct);
        }
    }
}
