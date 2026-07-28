using Application.DTOs.AI;
using Application.Interfaces.External;
using Application.Interfaces.Services;

namespace Application.Services
{
    public class DocumentExtractorService : IDocumentExtractorService
    {
        private readonly IDocumentExtractorFactory _extractorFactory;
        public DocumentExtractorService(IDocumentExtractorFactory extractorFactory)
        {
            _extractorFactory = extractorFactory;
        }

        public async Task<ExtractProcessResponse> ProcessUploadedFileAsync(Stream fileStream, string extension, CancellationToken ct)
        {
            var extractor = _extractorFactory.GetExtractor(extension);
            var text = await extractor.ExtractTextAsync(fileStream, extension, ct);

            return new ExtractProcessResponse() { Text = text, extractor = extractor };
        }
    }
}
