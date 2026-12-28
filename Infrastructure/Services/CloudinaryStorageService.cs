using Application.DTOs.External.FileStorage;
using Application.Interfaces.Services;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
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

        public async Task<string> UploadImageAsync(Stream fileStream, string fileName, UploadType type, CancellationToken cancellationToken = default)
        {
            return await UploadProcessAsync(fileName, GetPath(type, fileName), fileStream, cancellationToken);
        }

        public async Task<List<UploadImageResponse>> UploadImagesAsync(List<UploadImageRequest> requests, UploadType type, CancellationToken cancellationToken)
        {
            var guid = Guid.NewGuid();
            var uploadTasks = requests.Select(async request =>
            {
                var url = await UploadProcessAsync(request.Key, GetPath(type, request.Name, guid), request.File, cancellationToken);

                return new UploadImageResponse
                {
                    Key = request.Key,
                    Url = url
                };
            });

            var results = await Task.WhenAll(uploadTasks);
            return results.ToList();
        }

        public async Task<List<UploadAudioResponse<T>>> UploadAudiosAsync<T>(List<UploadAudioRequest<T>> requests, UploadType type, CancellationToken cancellationToken = default)
        {
            var uploadTasks = requests.Select(async request =>
            {
                var path = GetPath(type, request.Name);

                var url = await UploadAudioProcessAsync(request.Name, path, request.File, cancellationToken);

                return new UploadAudioResponse<T>
                {
                    Key = request.Key,
                    Name = request.Name,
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

        private async Task<string> UploadAudioProcessAsync(string fileName, string path, Stream fileStream, CancellationToken cancellationToken = default)
        {
            var uploadParams = new VideoUploadParams
            {
                File = new FileDescription(fileName, fileStream),
                PublicId = path,
                Overwrite = true
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams, cancellationToken);

            if (uploadResult.Error != null)
            {
                throw new Exception($"Cloudinary audio upload error: {uploadResult.Error.Message}");
            }

            return uploadResult.SecureUrl.ToString();
        }

        private string GetPath(UploadType type, string fileName, Guid? collectionId = null)
        {
            return type switch
            {
                UploadType.LessonImage => $"doit_lessons/{fileName}",
                UploadType.CardImage => $"doit_cards/{collectionId}/{fileName}",
                UploadType.CollocationAudio => $"doit_collocations/{fileName}",
                UploadType.UserImage => $"doit_users/{fileName}",
                UploadType.CollectionImage => $"doit_collections/{fileName}",
                UploadType.CardAudio => $"doit_card_audios/{fileName}",
                UploadType.DailyWordAudio => $"doit_daily_card_audio/{fileName}",
                _ => throw new ArgumentException($"Unsupported image type: {type}")
            };
        }
    }
}
    
