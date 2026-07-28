using System.Text;
using Application.Interfaces.External;
using UglyToad.PdfPig;

namespace Application.Services.DocumentTextExtractors
{
    public class PdfTextExtractor : IDocumentTextExtractor
    {
        public string[] SupportedExtensions => new[] { ".pdf" };

        private const int MaxPagesToExtract = 15;

        public async Task<string> ExtractTextAsync(Stream fileStream, string extension, CancellationToken ct)
        {
            return await Task.Run(() =>
            {
                var sb = new StringBuilder();

                using var pdfDocument = PdfDocument.Open(fileStream);

                int pagesToRead = Math.Min(pdfDocument.NumberOfPages, MaxPagesToExtract);

                for (int i = 1; i <= pagesToRead; i++)
                {
                    ct.ThrowIfCancellationRequested();

                    var page = pdfDocument.GetPage(i);
                    var text = page.Text;

                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        sb.AppendLine(text);
                    }
                }

                if (pdfDocument.NumberOfPages > MaxPagesToExtract)
                {
                    sb.AppendLine("\n[SYSTEM: Text truncated due to length limits.]");
                }

                return sb.ToString();
            }, ct);
        }
    }
}