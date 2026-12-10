using Application.DTOs.Collection.Request;
using Application.DTOs.Collection.Response;
using Application.DTOs.Internal;
using Application.DTOs.Search.Requests;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ICollectionRepository
    {
        Task<Guid> CreateAsync(Collection collection, CancellationToken cancellationToken);
        Task DeleteAsync(Collection collection, CancellationToken cancellationToken);
        Task<Collection> GetByPublicIdAsync(Guid publicId, CancellationToken cancellationToken);
        Task<Collection> GetByPublicIdWithAllAccessAsync(Guid publicId, CancellationToken cancellationToken);
        Task<Collection?> GetByPublicIdWithParentAsync(Guid publicId, CancellationToken cancellationToken);
        Task<Collection> GetByPublicIdWithDetailsAsync(Guid publicId, CancellationToken cancellationToken);
        Task<Collection?> GetByPublicIdWithItemsAsync(Guid publicId, CancellationToken cancellationToken);
        Task<Collection?> GetByPublicIdWithSettingsAsync(Guid publicId, long userId, CancellationToken ct);
        Task<Collection?> GetByPublicIdWithSubscriptionAsync(Guid publicId, long userId, CancellationToken cancellationToken);
        Task AddUserCollectionSubscriptionAsync(UserCollectionSubscriptions subs, CancellationToken cancellationToken);
        Task RemoveUserCollectionSubscription(UserCollectionSubscriptions subscription, CancellationToken ct);
        Task ClearSubscribeLinks(long collectionId, CancellationToken ct);
        Task<List<Collection>> GetByPublicIdsWithChildAndUserAccessAsync(long userId, List<Guid> publicIds, CancellationToken cancellationToken);
        Task TouchOpenTimeAsync(long userId, long collectionId, CancellationToken ct);
        Task<Collection?> GetByPublicIdWithDetailsAndItemsAsync(Guid publicId, CancellationToken cancellationToken);
        Task<Collection?> GetFullTreeByPublicIdAsync(Guid publicId, CancellationToken cancellationToken);
        Task<Collection> GetByPublicIdWithChildAndUserAccessAsync(long userId, Guid publicIds, CancellationToken cancellationToken);
        Task<Collection?> GetByPublicIdWithUserSettingsAsync(Guid publicId, long userId, CancellationToken cancellationToken);
        Task AddUserCollectionSettingsAsync(UserCollectionSettings settings, CancellationToken cancellationToken);
        Task<CollectionRawData?> GetCollectionRawDataAsync(Guid collectionId, long userId, CancellationToken ct);
        Task<List<ShortCollectionRawData>> GetMyCollectionByOpenAndSearchRequestRawAsync(long userId, SearchRequest req, CancellationToken ct);
        Task<List<ShortCollectionRawData>> GetMyCollectionsRawAsync(long userId, PaginationRequest req, CancellationToken ct);
        Task<List<ShortCollectionRawData>> GetLastOpenCollectionsRawAsync(long userId, PaginationRequest req, CancellationToken ct);
        Task<List<ShortCollectionRawData>> GetUserCollectionsRawAsync(long userId, Guid fromUserId, SearchRequest req, CancellationToken ct);
        Task<List<ShortCollectionRawData>> GetCollectionsBySearchRequestAsync(long userId, SearchRequest req, CancellationToken ct);
        Task<List<CollectionCardProjection>> GetCollectionCardsAsync(long userId, long collectionId, bool includeStatistics, CancellationToken ct);
        Task<List<SearchShortCollectionResponse>> GetMyCollectionsBySearchRequestAsync(long userId, SearchWithLessonOrCollectionRequest req, CancellationToken ct);
        Task<List<SearchShortCollectionResponse>> GetAddableCollectionsAsync(long userId, SearchAddableCollectionsRequest req, CancellationToken ct);
        Task<Dictionary<Guid, CollectionStatsDto>> GetStatsForCollectionsAsync(long userId, List<Guid> collectionPublicIds, bool includeFsrsStats, CancellationToken ct);
        Task RemoveSubscriptionAsync(long userId, long collectionId, long parentCollectionId, CancellationToken ct);
    }
}
