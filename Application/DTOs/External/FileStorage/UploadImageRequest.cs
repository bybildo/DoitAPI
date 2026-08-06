namespace Application.DTOs.External.FileStorage
{
    public record UploadImageRequest
    {
        public string Key { get; set; }
        public string Name { get; set; }
        public Stream File { get; set; }
    }
}
