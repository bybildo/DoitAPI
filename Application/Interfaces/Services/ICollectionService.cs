using Application.DTOs.Collection.Request;
using Application.DTOs.Collection.Response;
using Application.DTOs.Lessons.Responses;

public interface ICollectionService
{
    Task<Guid> AddCollectionAsync(long userId, AddCollectionRequest request, CancellationToken ct);
    Task DeleteCollectionAsync(long userId, Guid collectionId, CancellationToken ct);
    Task<Guid> AddToCollectionAsync(long userId, UpdateCollectionItemRequest request, CancellationToken ct);
    Task RemoveFromCollectionAsync(long userId, UpdateCollectionItemRequest request, CancellationToken ct);
    Task<CollectionResponse> GetCollectionAsync(long userId, Guid collectionId, CancellationToken ct);
    Task SetPrivacyAsync(long userId, SetPrivacyCollectionRequest request, CancellationToken ct);
    Task<PrivacySettingsResponse> GetPrivacySettingsAsync(long userId, Guid collectionId, CancellationToken ct);
}