using Application.DTOs.External.FileStorage;
using Application.Interfaces.Services;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using DocumentFormat.OpenXml.Bibliography;
using Domain.Enums;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services
{
    public class CloudinaryStorageService : IFileStorageService
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryStorageService(IConfiguration config)
        {
            var account = new Account(
                config["CloudinarySettings:CloudName"],
                config["CloudinarySettings:ApiKey"],
                config["CloudinarySettings:ApiSecret"]
            );

            _cloudinary = new Cloudinary(account);
            _cloudinary.Api.Secure = true;
        }

        public async Task<string> UploadImageAsync(Stream fileStream, string fileName, UploadImageType type, CancellationToken cancellationToken = default)
        {
            return await UploadProcessAsync(fileName, GetImagePath(type, fileName), fileStream, cancellationToken);
        }

        public async Task<List<UploadImageResponse>> UploadImagesAsync(List<UploadImageRequest> requests, UploadImageType type, CancellationToken cancellationToken)
        {
            var guid = Guid.NewGuid();
            var uploadTasks = requests.Select(async request =>
            {
                var url = await UploadProcessAsync(request.Key, GetImagePath(type, request.Name, guid), request.File, cancellationToken);

                return new UploadImageResponse
                {
                    Key = request.Key,
                    Url = url
                };
            });

            var results = await Task.WhenAll(uploadTasks);
            return results.ToList();
        }

        private async Task<string> UploadProcessAsync(string fileName, string path, Stream fileStream, CancellationToken cancellationToken = default)
        {
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(fileName, fileStream),
                PublicId = path,
                Overwrite = true,
                Transformation = new Transformation().Quality("auto").FetchFormat("auto")
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams, cancellationToken);

            if (uploadResult.Error != null)
            {
                throw new Exception($"Cloudinary upload error: {uploadResult.Error.Message}");
            }

            return uploadResult.SecureUrl.ToString();
        }

        private string GetImagePath(UploadImageType type, string fileName, Guid? collectionId = null)
        {
            return type switch
            {
                UploadImageType.Lesson => $"doit_lessons/{fileName}",
                UploadImageType.Card => $"doit_cards/{collectionId}/{fileName}",
                _ => throw new ArgumentException($"Unsupported image type: {type}")
            };
        }
    }
}

