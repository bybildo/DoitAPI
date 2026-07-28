namespace Application.Interfaces.External
{
    public interface IDocumentExtractorFactory
    {
        IDocumentTextExtractor GetExtractor(string fileExtension);
    }
}
