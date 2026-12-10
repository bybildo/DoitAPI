using Application.DTOs.Cards.Request;
using Application.DTOs.Cards.Responses;
using Application.DTOs.Collection.Request;
using Application.DTOs.Collection.Response;
using Application.DTOs.Internal;
using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
using Application.DTOs.Search.Requests;

public interface ICollectionService
{
    Task<Guid> AddCollectionAsync(long userId, AddCollectionRequest request, CancellationToken ct);
    Task DeleteCollectionAsync(long userId, Guid collectionId, CancellationToken ct);
    Task<Guid> AddToCollectionAsync(long userId, UpdateCollectionItemRequest request, CancellationToken ct);
    Task MoveToTheRoot(long userId, Guid collectionId, CancellationToken ct);
    Task RemoveFromCollectionAsync(long userId, UpdateCollectionItemRequest request, CancellationToken ct);
    Task<CollectionResponse> GetCollectionAsync(long userId, Guid collectionId, CancellationToken ct);
    Task SetPrivacyAsync(long userId, SetPrivacyCollectionRequest request, CancellationToken ct);
    Task<PrivacySettingsResponse> GetPrivacySettingsAsync(long userId, Guid collectionId, CancellationToken ct);
    Task<List<ShortCollectionResponse>> GetCollectionBySearchRequestAsync(long userId, SearchRequest searchRequest, CancellationToken ct);
    Task<List<ShortCollectionResponse>> GetMyCollectionsAsync(long userId, PaginationRequest paginationRequest, CancellationToken ct);
    Task<List<ShortCollectionResponse>> GetLastOpenCollectionsAsync(long userId, PaginationRequest paginationRequest, CancellationToken ct);
    Task<List<ShortCollectionResponse>> GetUserCollectionsAsync(long userId, Guid fromUserId, SearchRequest searchRequest, CancellationToken ct);
    Task<List<SearchShortCollectionResponse>> GetMyCollectionBySearchRequestAsync(long userId, SearchWithLessonOrCollectionRequest searchRequest, CancellationToken ct);
    Task<List<SearchShortCollectionResponse>> GetAddableCollectionsBySearchRequestAsync(long userId, SearchAddableCollectionsRequest req, CancellationToken ct);
    Task<List<ShortCollectionResponse>> GetMyCollectionByOpenAndSearchRequestAsync(long userId, SearchRequest searchRequest, CancellationToken ct);
    Task UpdateCollectionInformation(long userId, UpdateCollectionInformationRequest request, CancellationToken ct);
    Task<string> UpdateCollectionImageAsync(long userId, Guid collectionId, Stream image, CancellationToken ct);
    Task<Guid> CopyCollectionAsync(long userId, Guid collectionId, CancellationToken ct);
    Task UpdateFavoriteAsync(long userId, UpdateFavoriteRequest request, CancellationToken ct);
    Task SubscribeToCollection(long userId, Guid collectionId, Guid parentId, CancellationToken ct);
    Task UnsubscribeToCollection(long userId, Guid collectionId, Guid parentId, CancellationToken ct);
    Task<List<CardResponse>> GetCardsByCollectionIdAsync(long userId, Guid collectionId, CancellationToken ct);
    Task<FsrsSessionResponse> GetFsrsCardsByCollectionIdAsync(long userId, GetFsrsCardsRequest request, CancellationToken ct);
}
