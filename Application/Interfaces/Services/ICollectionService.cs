using Application.DTOs.Collection.Request;
using Application.DTOs.Collection.Response;

public interface ICollectionService
{
    Task<Guid> AddCollectionAsync(long userId, AddCollectionRequest request, CancellationToken ct);
    Task<Guid> AddToCollectionAsync(long userId, AddToCollectionRequest request, CancellationToken ct);
    Task<CollectionResponse> GetCollectionAsync(long userId, Guid collectionId, CancellationToken ct);
}