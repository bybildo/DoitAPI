using Application.Interfaces.External;

public class ImageBase64Extractor : IDocumentTextExtractor
{
    public string[] SupportedExtensions => new[] { ".jpg", ".jpeg", ".png", ".webp" };

    public async Task<string> ExtractTextAsync(Stream fileStream, string extension, CancellationToken ct)
    {
        using var memoryStream = new MemoryStream();
        await fileStream.CopyToAsync(memoryStream, ct);
        var base64 = Convert.ToBase64String(memoryStream.ToArray());

        string mimeType = extension.ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "image/jpeg"
        };

        return $"data:{mimeType};base64,{base64}";
    }
}