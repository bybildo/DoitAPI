namespace Application.DTOs.External.FileStorage
{
    public record UploadImageResponse
    {
        public string Key { get; init; }
        public string Url { get; init; }
    }
}
