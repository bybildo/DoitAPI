using Application.DTOs.AI;

namespace Application.Interfaces.Services
{
    public interface IDocumentExtractorService
    {
        Task<ExtractProcessResponse> ProcessUploadedFileAsync(Stream fileStream, string extension, CancellationToken ct);
    }
}
