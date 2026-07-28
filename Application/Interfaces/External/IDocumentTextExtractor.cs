namespace Application.Interfaces.External
{
    public interface IDocumentTextExtractor
    {
        string[] SupportedExtensions { get; }
        Task<string> ExtractTextAsync(Stream fileStream, string extension, CancellationToken ct);
    }
}
