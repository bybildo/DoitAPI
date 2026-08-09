using Application.DTOs.External.FileStorage;
using Domain.Enums;

namespace Application.Interfaces.Services
{
    public interface IFileStorageService
    {
        Task<string> UploadImageAsync(Stream fileStream, string fileName, UploadType type, CancellationToken cancellationToken);
        Task<List<UploadImageResponse>> UploadImagesAsync(List<UploadImageRequest> request, UploadType type, CancellationToken cancellationToken);
        Task<List<UploadAudioResponse<T>>> UploadAudiosAsync<T>(List<UploadAudioRequest<T>> requests, UploadType type, CancellationToken cancellationToken = default);
    }
}
