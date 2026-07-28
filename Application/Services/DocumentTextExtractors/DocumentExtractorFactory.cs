using Application.Interfaces.External;

namespace Application.Services.DocumentTextExtractors
{
    public class DocumentExtractorFactory : IDocumentExtractorFactory
    {
        private readonly IEnumerable<IDocumentTextExtractor> _extractors;

        public DocumentExtractorFactory(IEnumerable<IDocumentTextExtractor> extractors)
        {
            _extractors = extractors;
        }

        public IDocumentTextExtractor GetExtractor(string fileExtension)
        {
            var extension = fileExtension.ToLowerInvariant();

            var extractor = _extractors.FirstOrDefault(e => e.SupportedExtensions.Contains(extension));

            if (extractor == null)
            {
                throw new NotSupportedException($"The file format {extension} is currently not supported by the Doit platform.");
            }

            return extractor;
        }
    }
}
