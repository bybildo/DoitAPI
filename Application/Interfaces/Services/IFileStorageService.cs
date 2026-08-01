using Domain.Enums;

namespace Application.Interfaces.Services
{
    public interface IFileStorageService
    {
        Task<string> UploadImageAsync(Stream fileStream, string fileName, UploadImageType type, CancellationToken cancellationToken);
    }
}
