using Application.Interfaces.External;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Presentation;
using System.Text;

namespace Application.Services.DocumentTextExtractors
{
    public class PowerPointTextExtractor : IDocumentTextExtractor
    {
        public string[] SupportedExtensions => new[] { ".pptx" };

        public async Task<string> ExtractTextAsync(Stream fileStream, string extension, CancellationToken ct)
        {
            return await Task.Run(() =>
            {
                using var pptDocument = PresentationDocument.Open(fileStream, false);
                var presentationPart = pptDocument.PresentationPart;

                if (presentationPart == null) return string.Empty;

                var sb = new StringBuilder();

                foreach (var slideId in presentationPart.Presentation.SlideIdList.Elements<SlideId>())
                {
                    ct.ThrowIfCancellationRequested();

                    var slidePart = (SlidePart)presentationPart.GetPartById(slideId.RelationshipId);

                    if (slidePart?.Slide != null)
                    {
                        foreach (var text in slidePart.Slide.Descendants<DocumentFormat.OpenXml.Drawing.Text>())
                        {
                            if (!string.IsNullOrWhiteSpace(text.Text))
                            {
                                sb.AppendLine(text.Text);
                            }
                        }
                    }
                }

                return sb.ToString();
            }, ct);
        }
    }
}

