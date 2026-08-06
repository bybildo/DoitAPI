using Application.DTOs.External.FileStorage;
using Application.Interfaces.Services;
using Azure.Core;
using Domain.Enums;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/images")]
    public class ImageController : BaseController
    {
        IFileStorageService _fileStorageService;

        public ImageController(IFileStorageService fileStorageService)
        {
            _fileStorageService = fileStorageService;
        }
        
        [HttpPost("uploadCardsImages")]
        [Consumes("multipart/form-data")]
        [Authorize]
        public async Task<List<UploadImageResponse>> UploadImages([FromForm] List<WebApi.DTOs.UploadImageRequest> requests, CancellationToken ct)
        {
            if (requests == null || requests.Count == 0)
            {
                throw new EntityCreationException("No files were provided.");
            }

            var allowedContentTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/webp" };

            foreach (var request in requests)
            {
                if (request.File == null || request.File.Length == 0)
                {
                    throw new EntityCreationException($"The file for key '{request.Key}' was not transferred or is empty.");
                }

                if (!allowedContentTypes.Contains(request.File.ContentType))
                {
                    throw new EntityCreationException($"Invalid file format for '{request.File.FileName}'. Only JPG, PNG, and WebP are allowed.");
                }
            }

            var serviceRequests = new List<Application.DTOs.External.FileStorage.UploadImageRequest>();
            foreach (var request in requests)
            {
                var stream = request.File.OpenReadStream();

                serviceRequests.Add(new Application.DTOs.External.FileStorage.UploadImageRequest
                {
                    Key = request.Key,
                    Name = request.File.FileName,
                    File = stream
                });
            }

            var result = await _fileStorageService.UploadImagesAsync(serviceRequests, UploadImageType.Card, ct);
            return result;
        }
    }
}
