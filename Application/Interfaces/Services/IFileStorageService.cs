using Application.DTOs.External.FileStorage;
using Domain.Enums;

namespace Application.Interfaces.Services
{
    public interface IFileStorageService
    {
        Task<string> UploadImageAsync(Stream fileStream, string fileName, UploadImageType type, CancellationToken cancellationToken);
        Task<List<UploadImageResponse>> UploadImagesAsync(List<UploadImageRequest> request, UploadImageType type, CancellationToken cancellationToken);
    }
}
