using Application.DTOs.Cards.Request;
using Application.DTOs.Cards.Responses;
using Application.DTOs.Collection.Request;
using Application.DTOs.Collection.Response;
using Application.DTOs.Internal;
using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
using Application.DTOs.Search.Requests;
using Application.Interfaces.External;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Services
{
    public class CollectionService : ICollectionService
    {
        private readonly ICollectionRepository _collectionRepository;
        private readonly ILessonRepository _lessonRepository;
        private readonly ILessonService _lessonService;
        private readonly IUserRepository _userRepository;
        private readonly ICollectionPrivacyService _privacyService;
        private readonly ILessonPrivacyService _lessonPrivacyService;
        private readonly IFileStorageService _fileStorageService;
        private readonly ICardStatisticsRepository _cardStatisticsRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CollectionService(ICollectionRepository collectionRepository, ILessonRepository lessonRepository, IUnitOfWork unitOfWork, ILessonService lessonService, IUserRepository userRepository, ILessonPrivacyService lessonPrivacyService,
            ICollectionPrivacyService privacyService, IFileStorageService fileStorageService, ICardStatisticsRepository cardStatisticsRepository)
        {
            _collectionRepository = collectionRepository;
            _lessonRepository = lessonRepository;
            _lessonService = lessonService;
            _userRepository = userRepository;
            _privacyService = privacyService;
            _lessonPrivacyService = lessonPrivacyService;
            _unitOfWork = unitOfWork;
            _fileStorageService = fileStorageService;
            _cardStatisticsRepository = cardStatisticsRepository;
        }

        #region Collections
        public async Task<Guid> AddCollectionAsync(long userId, AddCollectionRequest request, CancellationToken ct)
        {
            Collection? parentCollection = null;

            if (request.ParentId != null)
            {
                parentCollection = await _collectionRepository.GetByPublicIdWithAllAccessAsync(request.ParentId.Value, ct);

                if (parentCollection == null || parentCollection.UserId != userId)
                    throw new EntityNotFoundException("Parent collection not found or access denied.");
            }

            var collection = new Collection(request.Title, request.Description, parentCollection)
            {
                UserId = userId
            };

            if (parentCollection != null)
            {
                collection.PrivacyType = parentCollection.PrivacyType;

                if (parentCollection.UserCollectionAccess != null)
                    foreach (var access in parentCollection.UserCollectionAccess)
                        collection.UserCollectionAccess.Add(new UserCollectionAccess(access.UserId, collection));
            }

            var id = await _collectionRepository.CreateAsync(collection, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return id;
        }

        public async Task DeleteCollectionAsync(long userId, Guid collectionId, CancellationToken ct)
        {
            var collection = await _collectionRepository.GetByPublicIdAsync(collectionId, ct);

            if (collection == null || collection.UserId != userId)
                throw new EntityNotFoundException("Collection not found or access denied.");

            await _collectionRepository.DeleteAsync(collection, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task<Guid> AddToCollectionAsync(long userId, UpdateCollectionItemRequest request, CancellationToken ct)
        {
            var collection = await _collectionRepository.GetByPublicIdWithDetailsAndItemsAsync(request.CollectionId, ct);

            if (collection == null || collection.UserId != userId)
                throw new EntityNotFoundException("Collection not found or access denied.");

            if (request.CollectionIds.Any())
            {
                if (collection.Level > CollectionConstants.LastFolderLevelWithSubfolders)
                    throw new InvalidOperationException("This folder cannot contain subfolders.");

                var subCollections = await _collectionRepository.GetByPublicIdsWithChildAndUserAccessAsync(userId, request.CollectionIds, ct);
                bool addedSubcollection = false;

                foreach (var subCollection in subCollections)
                {
                    if (subCollection.UserId != userId)
                        throw new EntityNotFoundException("Subcollection not found or access denied.");

                    if (subCollection.Id == collection.Id)
                        throw new InvalidOperationException("Cannot move a collection into itself.");

                    if ((subCollection.ChildCollections != null && subCollection.ChildCollections.Any())
                        || (subCollection.ChildUserCollectionSubscriptions != null && subCollection.ChildUserCollectionSubscriptions.Any()))
                        throw new InvalidOperationException("Subcollection cannot contain subfolders or subscriptions.");

                    if (subCollection.ParentCollectionId == collection.Id)
                        continue;

                    subCollection.ParentCollectionId = collection.Id;
                    subCollection.Level = (sbyte)(collection.Level + 1);
                    await _collectionRepository.RemoveSubscriptionAsync(userId, subCollection.Id, collection.Id, ct);

                    if (collection.PrivacyType != PrivacyType.Public && collection.PrivacyType != PrivacyType.Private)
                    {
                        subCollection.PrivacyType = collection.PrivacyType;

                        if (collection.UserCollectionAccess != null)
                        {
                            var existingUserIds = subCollection.UserCollectionAccess
                                .Select(a => a.UserId)
                                .ToHashSet();

                            foreach (var access in collection.UserCollectionAccess)
                            {
                                if (!existingUserIds.Contains(access.UserId))
                                {
                                    subCollection.UserCollectionAccess.Add(new UserCollectionAccess(access.UserId, subCollection));
                                }
                            }
                        }
                    }

                    addedSubcollection = true;
                }

                if (addedSubcollection)
                    await _collectionRepository.ClearSubscribeLinks(collection.Id, ct);
            }

            if (request.LessonIds.Any())
            {
                var lessons = await _lessonRepository.GetByPublicIdsWithUserAccessAsync(userId, request.LessonIds, ct);

                var existingLessonIds = collection.CollectionLessons.Select(cl => cl.LessonId).ToHashSet();

                foreach (var lesson in lessons)
                {
                    if (!_lessonPrivacyService.HasAccess(userId, lesson))
                        throw new EntityNotFoundException("Lesson not found.");

                    if (existingLessonIds.Contains(lesson.Id))
                        continue;

                    collection.CollectionLessons.Add(new CollectionLesson(collection, lesson.Id));
                    existingLessonIds.Add(lesson.Id);
                }
            }

            collection.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync(ct);
            return collection.PublicId;
        }

        public async Task<Guid> CopyCollectionAsync(long userId, Guid collectionId, CancellationToken ct)
        {
            var original = await _collectionRepository.GetFullTreeByPublicIdAsync(collectionId, ct);

            if (original == null || !_privacyService.HasAccess(userId, original))
                throw new EntityNotFoundException("Collection not found.");

            if (original.UserId != userId && original.PrivacyType != PrivacyType.Public)
                throw new EntityNotFoundException("You can copy only public lessons.");

            const string suffix = " (Copy)";
            string copyTitle = original.Title;
            if (!copyTitle.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
            {
                int maxBaseLength = LessonConstants.MaxTitleLength - suffix.Length;
                if (copyTitle.Length > maxBaseLength)
                    copyTitle = copyTitle.Substring(0, maxBaseLength);
                copyTitle += suffix;
            }

            var clonedCollection = new Collection(copyTitle, original.Description)
            {
                UserId = userId,
                PrivacyType = PrivacyType.Private,
                CopyFromId = original.Id,
                ImageUrl = original.ImageUrl
            };

            if (original.CollectionLessons != null)
            {
                foreach (var cl in original.CollectionLessons)
                {
                    clonedCollection.CollectionLessons.Add(new CollectionLesson(clonedCollection, cl.LessonId));
                }
            }

            if (original.ChildCollections != null)
            {
                foreach (var child in original.ChildCollections)
                {
                    if (child == null || (child.UserId != userId && child.PrivacyType != PrivacyType.Public))
                        continue;

                    var clonedChild = new Collection(child.Title, child.Description, clonedCollection)
                    {
                        UserId = userId,
                        PrivacyType = PrivacyType.Private,
                        CopyFromId = child.Id
                    };

                    if (child.CollectionLessons != null)
                    {
                        foreach (var childCl in child.CollectionLessons)
                        {
                            clonedChild.CollectionLessons.Add(new CollectionLesson(clonedChild, childCl.LessonId));
                        }
                    }

                    clonedCollection.ChildCollections.Add(clonedChild);
                }
            }

            if (original.ChildUserCollectionSubscriptions != null)
            {
                foreach (var sub in original.ChildUserCollectionSubscriptions)
                {
                    if (sub.Collection == null)
                        continue;

                    clonedCollection.ChildUserCollectionSubscriptions.Add(new UserCollectionSubscriptions(userId, sub.CollectionId)
                    {
                        ParentCollection = clonedCollection
                    });
                }
            }

            await _collectionRepository.CreateAsync(clonedCollection, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return clonedCollection.PublicId;
        }

        public async Task MoveToTheRoot(long userId, Guid collectionId, CancellationToken ct)
        {
            var collection = await _collectionRepository.GetByPublicIdWithParentAsync(collectionId, ct);

            if (collection == null || collection.UserId != userId)
                throw new EntityNotFoundException("Collection not found or access denied.");

            if (collection.ParentCollection == null)
                return;

            collection.ParentCollection.UpdatedAt = DateTime.UtcNow;
            collection.ParentCollectionId = null;
            collection.Level = 0;

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task RemoveFromCollectionAsync(long userId, UpdateCollectionItemRequest request, CancellationToken ct)
        {
            var collection = await _collectionRepository.GetByPublicIdWithItemsAsync(request.CollectionId, ct);

            if (collection == null || !_privacyService.HasAccess(userId, collection))
                throw new EntityNotFoundException("Collection not found or access denied.");

            if (request.LessonIds.Any())
            {
                var lessonsToRemove = collection.CollectionLessons.Where(cl => request.LessonIds.Contains(cl.Lesson.PublicId)).ToList();

                foreach (var lessonLink in lessonsToRemove)
                    collection.CollectionLessons.Remove(lessonLink);
            }

            if (request.CollectionIds.Any())
            {
                var subCollectionsToRemove = collection.ChildCollections.Where(c => request.CollectionIds.Contains(c.PublicId)).ToList();

                foreach (var subCollection in subCollectionsToRemove)
                    await _collectionRepository.DeleteAsync(subCollection, ct);
            }

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task<CollectionResponse> GetCollectionAsync(long userId, Guid collectionId, CancellationToken ct)
        {
            var raw = await _collectionRepository.GetCollectionRawDataAsync(collectionId, userId, ct);

            if (raw == null || (raw.PrivacyType != PrivacyType.Public && raw.UserId != userId && !raw.AllowedUserIds.Contains(userId)))
            {
                throw new EntityNotFoundException("Collection not found or access denied.");
            }

            await _collectionRepository.TouchOpenTimeAsync(userId, raw.Id, ct);

            var allLessonPublicIds = raw.DirectLessonPublicIds
                .Concat(raw.ChildCollections.SelectMany(ch => ch.ChildLessonPublicIds))
                .Distinct()
                .ToList();

            var lessons = await _lessonService.GetLessonsShortListByIdsAsync(userId, allLessonPublicIds, ct);
            var lessonMap = lessons.ToDictionary(l => l.Id);

            var directLessons = raw.DirectLessonPublicIds
                .Where(lessonMap.ContainsKey)
                .Select(id => lessonMap[id])
                .ToList();

            var childResponses = raw.ChildCollections.Select(child =>
            {
                var childLessons = child.ChildLessonPublicIds
                    .Where(lessonMap.ContainsKey)
                    .Select(id => lessonMap[id])
                    .ToList();

                var childMastery = AggregateLessonsMastery(childLessons);

                return new ShortCollectionResponse
                {
                    Id = child.PublicId,
                    Title = child.Title,
                    ImageUrl = child.ImageUrl,
                    LessonCount = child.LessonCount,
                    CollectionCount = child.CollectionCount,
                    CardCount = childLessons.Sum(l => l.CardsCount),
                    UpdatedAt = child.UpdatedAt.Value,
                    OpenedAt = child.OpenedAt,
                    FsrsDueCount = childLessons.Sum(l => l.FsrsDueCount),
                    FsrsNewCount = childLessons.Sum(l => l.FsrsNewCount),
                    MasteryProgressPercent = childMastery,
                    IsAuthor = child.IsAuthor,
                    PrivacyType = child.PrivacyType,
                    IsSubscribe = child.IsSubscribe
                };
            }).ToList();

            var allAccessibleLessons = directLessons
                .Concat(raw.ChildCollections
                    .SelectMany(ch => ch.ChildLessonPublicIds)
                    .Where(lessonMap.ContainsKey)
                    .Select(id => lessonMap[id]))
                .DistinctBy(l => l.Id)
                .ToList();

            var totalMastery = AggregateLessonsMastery(allAccessibleLessons);
            int totalCardsCount = allAccessibleLessons.Sum(l => l.CardsCount);

            List<TeachingMethodsType> teachingMethods = TeachingMethodUtils.GetAvailableTeachingMethods(totalCardsCount, raw.HasSentences, raw.HasWords,
                raw.HasLanguageAudio, raw.HasLanguageWordsAudio);

            DateTime? fsrsRecommendedTime = null;

            if (allAccessibleLessons.Count > 0)
            {
                var userSettings = await _userRepository.GetUserSettingsAsync(userId, ct);
                fsrsRecommendedTime = userSettings?.GetRecommendedNextSessionTime(DateTime.UtcNow);
            }

            return new CollectionResponse
            {
                Id = raw.PublicId,
                Title = raw.Title,
                Description = raw.Description,
                MasteryProgress = totalMastery,
                LessonCount = raw.LessonCount,
                CollectionCount = raw.CollectionCount,
                ParentCollectionId = raw.ParentPublicId,
                TitleGuidResponse = raw.TitleGuidResponse,
                Child = childResponses,
                TeachingMethods = teachingMethods,
                Lessons = directLessons,
                AuthorId = raw.AuthorId,
                AuthorName = raw.AuthorName,
                AuthorUrl = raw.AuthorUrl,
                IsFavorite = raw.IsFavorite,
                PrivacyType = raw.PrivacyType,
                IsAuthor = raw.UserId == userId,
                UpdatedAt = raw.UpdatedAt,
                LastOpenedAt = raw.LastOpenedAt,
                CreatedAt = raw.CreatedAt,
                CardCount = totalCardsCount,
                ImageUrl = raw.ImageUrl,
                FsrsRecommendedTime = fsrsRecommendedTime
            };
        }

        private static MasteryProgressPercentDto AggregateLessonsMastery(List<LessonsShortListResponse> lessons)
        {
            if (lessons.Count == 0)
                return new MasteryProgressPercentDto();

            int totalCards = lessons.Sum(l => l.CardsCount);
            double memSum = 0, revSum = 0, learnSum = 0, relearnSum = 0;

            if (totalCards > 0)
            {
                foreach (var l in lessons)
                {
                    if (l.CardsCount == 0 || l.MasteryProgressPercent == null) continue;
                    memSum += l.MasteryProgressPercent.Memorization * l.CardsCount;
                    revSum += l.MasteryProgressPercent.FsrsReview * l.CardsCount;
                    learnSum += l.MasteryProgressPercent.FsrsLearning * l.CardsCount;
                    relearnSum += l.MasteryProgressPercent.FsrsRelearning * l.CardsCount;
                }

                memSum /= totalCards;
                revSum /= totalCards;
                learnSum /= totalCards;
                relearnSum /= totalCards;
            }
            else
            {
                memSum = lessons.Average(l => l.MasteryProgressPercent?.Memorization ?? 0);
            }

            int reviewPct = (int)Math.Round(revSum);
            int learningPct = (int)Math.Round(learnSum);
            int relearningPct = (int)Math.Round(relearnSum);

            int overflow = (reviewPct + learningPct + relearningPct) - 100;
            if (overflow > 0)
            {
                if (reviewPct >= learningPct && reviewPct >= relearningPct) reviewPct -= overflow;
                else if (learningPct >= relearningPct) learningPct -= overflow;
                else relearningPct -= overflow;
            }

            return new MasteryProgressPercentDto
            {
                Memorization = (byte)Math.Clamp((int)Math.Round(memSum), 0, 100),
                FsrsReview = (byte)Math.Clamp(reviewPct, 0, 100),
                FsrsLearning = (byte)Math.Clamp(learningPct, 0, 100),
                FsrsRelearning = (byte)Math.Clamp(relearningPct, 0, 100)
            };
        }

        public async Task UpdateCollectionInformation(long userId, UpdateCollectionInformationRequest request, CancellationToken ct)
        {
            var collection = await _collectionRepository.GetByPublicIdAsync(request.CollectionId, ct);

            if (collection == null || collection.User.Id != userId)
                throw new EntityNotFoundException(DomainErrors.CollectionDoesNotExist);

            if (request.Title != null && (request.Title.Length > LessonConstants.MaxTitleLength || request.Title.Length == 0))
                throw new EntityCreationException("Title must be between 2 and" + LessonConstants.MaxTitleLength + " characters.");

            if (request.Description != null && request.Description.Length > LessonConstants.MaxDescriptionLength)
                throw new EntityCreationException("Description mus  t be less than" + LessonConstants.MaxDescriptionLength + " characters.");

            if (request.Title != null) collection.Title = request.Title;
            if (request.Description != null) collection.Description = request.Description;
            if (request.Privacy != null)
            {
                await SetPrivacyAsync(collection, new SetPrivacyCollectionRequest()
                {
                    PrivacyType = request.Privacy.Value,
                    Password = request.Password,
                    UsersIds = request.UsersIds
                }, ct);
            }

            if (request.Title != null || request.Description != null || request.Privacy != null)
                collection.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task<string> UpdateCollectionImageAsync(long userId, Guid collectionId, Stream image, CancellationToken ct)
        {
            var collection = await _collectionRepository.GetByPublicIdAsync(collectionId, ct);

            if (collection == null || collection.User.Id != userId)
                throw new EntityNotFoundException(DomainErrors.CollectionDoesNotExist);

            var imageUrl = await _fileStorageService.UploadImageAsync(image, collection.PublicId.ToString(), UploadType.CollectionImage, ct);

            collection.ImageUrl = imageUrl;
            collection.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync(ct);
            return imageUrl;
        }
        #endregion

        #region CollectionList
        public async Task<List<ShortCollectionResponse>> GetMyCollectionsAsync(long userId, PaginationRequest paginationRequest, CancellationToken ct)
        {
            var rawCollections = await _collectionRepository.GetMyCollectionsRawAsync(userId, paginationRequest, ct);
            return await AttachProgressAsync(userId, rawCollections, ct);
        }

        public async Task<List<ShortCollectionResponse>> GetLastOpenCollectionsAsync(long userId, PaginationRequest paginationRequest, CancellationToken ct)
        {
            var rawCollections = await _collectionRepository.GetLastOpenCollectionsRawAsync(userId, paginationRequest, ct);
            return await AttachProgressAsync(userId, rawCollections, ct);
        }

        public async Task<List<ShortCollectionResponse>> GetUserCollectionsAsync(long userId, Guid fromUserId, SearchRequest searchRequest, CancellationToken ct)
        {
            var rawCollections = await _collectionRepository.GetUserCollectionsRawAsync(userId, fromUserId, searchRequest, ct);
            return await AttachProgressAsync(userId, rawCollections, ct);
        }

        public async Task<List<SearchShortCollectionResponse>> GetMyCollectionBySearchRequestAsync(long userId, SearchWithLessonOrCollectionRequest searchRequest, CancellationToken ct)
        {
            var rawCollections = await _collectionRepository.GetMyCollectionsBySearchRequestAsync(userId, searchRequest, ct);
            return rawCollections;
        }

        public async Task<List<SearchShortCollectionResponse>> GetAddableCollectionsBySearchRequestAsync(long userId, SearchAddableCollectionsRequest req, CancellationToken ct)
        {
            var rawCollection = await _collectionRepository.GetAddableCollectionsAsync(userId, req, ct);
            return rawCollection;
        }

        public async Task<List<ShortCollectionResponse>> GetMyCollectionByOpenAndSearchRequestAsync(long userId, SearchRequest searchRequest, CancellationToken ct)
        {
            var rawCollections = await _collectionRepository.GetMyCollectionByOpenAndSearchRequestRawAsync(userId, searchRequest, ct);
            return await AttachProgressAsync(userId, rawCollections, ct, isAttachProgress: true);
        }

        public async Task<List<ShortCollectionResponse>> GetCollectionBySearchRequestAsync(long userId, SearchRequest searchRequest, CancellationToken ct)
        {
            var rawCollections = await _collectionRepository.GetCollectionsBySearchRequestAsync(userId, searchRequest, ct);
            return await AttachProgressAsync(userId, rawCollections, ct, searchRequest.InteractedOnly);
        }

        private async Task<List<ShortCollectionResponse>> AttachProgressAsync(long userId, List<ShortCollectionRawData> rawCollections, CancellationToken ct, bool isAttachProgress = true)
        {
            if (!rawCollections.Any())
                return new List<ShortCollectionResponse>();

            var collectionIds = rawCollections.Select(c => c.Id).ToList();
            var statsDict = await _collectionRepository.GetStatsForCollectionsAsync(userId, collectionIds, isAttachProgress, ct);

            return rawCollections.Select(c =>
            {
                statsDict.TryGetValue(c.Id, out var stats);

                return new ShortCollectionResponse
                {
                    Id = c.Id,
                    Title = c.Title,
                    ImageUrl = c.ImageUrl,
                    LessonCount = stats?.LessonCount ?? c.LessonCount,
                    CollectionCount = c.CollectionCount,
                    CardCount = stats?.CardCount ?? 0,
                    UpdatedAt = c.UpdatedAt,
                    OpenedAt = c.OpenedAt,
                    FsrsDueCount = stats?.FsrsDueCount ?? 0,
                    FsrsNewCount = stats?.FsrsNewCount ?? 0,
                    IsSubscribe = c.IsSubscribe,
                    MasteryProgressPercent = stats?.MasteryProgressPercent ?? new MasteryProgressPercentDto()
                };
            }).ToList();
        }
        #endregion

        #region UserCollictionAccess

        public async Task SetPrivacyAsync(long userId, SetPrivacyCollectionRequest request, CancellationToken ct)
        {
            var collection = await _collectionRepository.GetByPublicIdWithDetailsAsync(request.CollectionId, ct);

            if (collection == null || collection.UserId != userId)
                throw new EntityNotFoundException("Collection not found or access denied.");

            if (collection.ParentCollection != null)
                throw new EntityCreationException("This folder inherits access from the parent folder.");

            await SetPrivacyAsync(collection, request, ct);
        }

        private async Task SetPrivacyAsync(Collection collection, SetPrivacyCollectionRequest request, CancellationToken ct)
        {
            collection.PrivacyType = request.PrivacyType;

            if (request.PrivacyType == PrivacyType.ByPassword)
            {
                if (string.IsNullOrWhiteSpace(request.Password))
                    throw new EntityCreationException("Password is required.");

                collection.Password = request.Password;
            }
            else
                collection.Password = null;

            var targetUserGuids = request.PrivacyType == PrivacyType.ByUsername ? request.UsersIds : new List<Guid>();

            var newUserIds = await UpdateAccessAsync(collection, targetUserGuids, ct);

            if (collection.ChildCollections.Any())
            {
                foreach (var childCollection in collection.ChildCollections)
                {
                    childCollection.PrivacyType = collection.PrivacyType;
                    childCollection.Password = collection.Password;
                    childCollection.UserCollectionAccess.Clear();

                    if (request.PrivacyType == PrivacyType.ByUsername)
                    {
                        foreach (var uid in newUserIds)
                        {
                            childCollection.UserCollectionAccess.Add(new UserCollectionAccess(uid, childCollection));
                        }
                    }
                }
            }

            await _unitOfWork.SaveChangesAsync(ct);
        }

        private async Task<List<long>> UpdateAccessAsync(Collection collection, List<Guid> accessUsers, CancellationToken ct)
        {
            var newUserIds = accessUsers.Any() ? await _userRepository.GetIdsByPublicIdsAsync(accessUsers, ct) : new List<long>();
            var newUserSet = new HashSet<long>(newUserIds);

            if (collection.UserCollectionAccess.Any())
            {
                var removedAccesses = collection.UserCollectionAccess.Where(a => !newUserSet.Contains(a.UserId)).ToList();
                foreach (var item in removedAccesses)
                    collection.UserCollectionAccess.Remove(item);

                var existingUserSet = new HashSet<long>(collection.UserCollectionAccess.Select(a => a.UserId));
                foreach (var id in newUserSet.Where(id => !existingUserSet.Contains(id)))
                    collection.UserCollectionAccess.Add(new UserCollectionAccess(id, collection));

                return newUserIds;
            }

            var oldUserIds = await _privacyService.GetExistingAccessUserIdsAsync(collection.Id, ct);
            var oldUserSet = new HashSet<long>(oldUserIds);

            var addedAccesses = newUserSet.Where(id => !oldUserSet.Contains(id)).Select(id => new UserCollectionAccess(id, collection)).ToList();
            var removedOldAccesses = oldUserSet.Where(id => !newUserSet.Contains(id)).Select(id => new UserCollectionAccess(id, collection)).ToList();

            if (addedAccesses.Any()) await _privacyService.AddUsersAccessAsync(addedAccesses, ct, false);
            if (removedOldAccesses.Any()) await _privacyService.DeleteUserAccessAsync(removedOldAccesses, ct, false);

            return newUserIds;
        }

        public async Task<PrivacySettingsResponse> GetPrivacySettingsAsync(long userId, Guid collectionId, CancellationToken ct)
        {
            var collection = await _collectionRepository.GetByPublicIdWithAllAccessAsync(collectionId, ct);

            if (collection == null || collection.UserId != userId)
                throw new EntityNotFoundException(DomainErrors.CollectionDoesNotExist);

            if (collection.PrivacyType == PrivacyType.ByPassword)
                return new PrivacySettingsResponse() { Password = collection.Password };

            if (collection.PrivacyType == PrivacyType.ByUsername)
            {
                if (collection.UserCollectionAccess.Any())
                {
                    var userIds = collection.UserCollectionAccess.Select(x => x.UserId).ToList();
                    var users = await _userRepository.GetByIdsAsync(userIds, ct);
                    var accessByUserId = collection.UserCollectionAccess.ToDictionary(x => x.UserId);

                    return new PrivacySettingsResponse()
                    {
                        UserAccess = users
                            .OrderByDescending(x => accessByUserId[x.Id].AddedAt)
                            .Select(x => new UsersAcessesResponse
                            {
                                UserId = x.PublicId.ToString(),
                                Name = x.Name,
                                Username = x.Username,
                                PictureUrl = x.PictureUrl,
                                AddedAt = accessByUserId[x.Id].AddedAt
                            })
                            .ToList()
                    };
                }
            }

            return new PrivacySettingsResponse();
        }

        #endregion

        #region UserCollectionSettings
        public async Task UpdateFavoriteAsync(long userId, UpdateFavoriteRequest request, CancellationToken ct)
        {
            var collection = await _collectionRepository.GetByPublicIdWithUserSettingsAsync(request.MaterialId, userId, ct);

            if (collection == null)
                throw new EntityNotFoundException(DomainErrors.CollectionDoesNotExist);

            var existingSettings = collection.UserCollectionSettings.FirstOrDefault();
            if (existingSettings == null)
            {
                var newSettings = new UserCollectionSettings(userId, collection.Id) { IsFavorite = request.IsFavorite };
                await _collectionRepository.AddUserCollectionSettingsAsync(newSettings, ct);
            }
            else
                existingSettings.IsFavorite = request.IsFavorite;

            await _unitOfWork.SaveChangesAsync(ct);
        }
        #endregion

        #region UserCollectionSubscibe
        public async Task SubscribeToCollection(long userId, Guid collectionId, Guid parentId, CancellationToken ct)
        {
            if (collectionId == parentId)
                throw new EntityNotFoundException("You cannot place a subscription in this folder.");

            Collection parent = await _collectionRepository.GetByPublicIdAsync(parentId, ct);

            if (parent == null || parent.UserId != userId)
                throw new EntityNotFoundException("Parent collection not found or access denied.");

            var collection = await _collectionRepository.GetByPublicIdWithSubscriptionAsync(collectionId, userId, ct);

            if (collection.ParentCollectionId == parent.Id)
                throw new InvalidOperationException("This collection is already inside the selected folder.");

            if (collection == null || !_privacyService.HasAccess(userId, collection))
                throw new EntityNotFoundException("Collection not found or access denied.");

            if (collection.Level == 0 && (collection.ChildCollections.Count > 0 || collection.ChildUserCollectionSubscriptions.Count > 0))
                throw new EntityNotFoundException("You can subscribe to a folder that does not contain any other folders.");

            if (parent.Level == 1)
                throw new EntityNotFoundException("A nested folder cannot contain subfolders.");

            if (collection.UserCollectionSubscriptions.Any(s => s.UserId == userId && s.ParentCollectionId == parent.Id))
                return;


            var newSubs = new UserCollectionSubscriptions(userId, collection.Id) { ParentCollectionId = parent.Id };
            await _collectionRepository.AddUserCollectionSubscriptionAsync(newSubs, ct);
            await _collectionRepository.ClearSubscribeLinks(parent.Id, ct);

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task UnsubscribeToCollection(long userId, Guid collectionId, Guid parentId, CancellationToken ct)
        {
            Collection parent = await _collectionRepository.GetByPublicIdAsync(parentId, ct);

            if (parent == null || parent.UserId != userId)
                throw new EntityNotFoundException("Parent collection not found or access denied.");

            var collection = await _collectionRepository.GetByPublicIdWithSubscriptionAsync(collectionId, userId, ct);

            if (collection == null || !_privacyService.HasAccess(userId, collection))
                throw new EntityNotFoundException("Collection not found or access denied.");

            var subscription = collection.UserCollectionSubscriptions.FirstOrDefault(s => s.UserId == userId && s.ParentCollectionId == parent.Id);

            if (subscription == null)
                return;

            await _collectionRepository.RemoveUserCollectionSubscription(subscription, ct);

            await _unitOfWork.SaveChangesAsync(ct);
        }
        #endregion

        #region Cards
        public async Task<List<CardResponse>> GetCardsByCollectionIdAsync(long userId, Guid collectionId, CancellationToken ct)
        {
            var collection = await GetCollectionAndTouchOpenedAtAsync(userId, collectionId, ct);

            var rawCards = await _collectionRepository.GetCollectionCardsAsync(
                userId, collection.Id, includeStatistics: false, ct);

            await _unitOfWork.SaveChangesAsync(ct);

            return rawCards.Select(MapToCardResponse).ToList();
        }

        public async Task<FsrsSessionResponse> GetFsrsCardsByCollectionIdAsync(long userId, GetFsrsCardsRequest request, CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            var today = DateOnly.FromDateTime(now);

            var collection = await GetCollectionAndTouchOpenedAtAsync(userId, request.contentId, ct);

            var userSettings = await _userRepository.GetUserSettingsAsync(userId, ct);
            if (userSettings == null)
            {
                userSettings = new UserSettings(userId, FsrsConstants.DefaultDailyEnergy);
                await _userRepository.AddUserSettingsAsync(userSettings, ct);
            }
            else
            {
                userSettings.ResetDailyEnergyIfNeeded(today);
            }

            double sessionEnergy = FsrsConstants.MaxSessionEnergy;
            if (userSettings.CurrentEnergy == 0 && userSettings.DailyEnergy == 20)
            {
                sessionEnergy = 20;
            }

            bool isEnergyIgnored = userSettings.IsEnergyIgnored;

            if (!isEnergyIgnored)
            {
                if (userSettings.CurrentEnergy >= userSettings.DailyEnergy)
                    throw new QuotaFulfilledException("");

                double remainingEnergy = userSettings.DailyEnergy - userSettings.CurrentEnergy;
                sessionEnergy = Math.Min(remainingEnergy, sessionEnergy);
            }

            await _unitOfWork.SaveChangesAsync(ct);

            var rawCards = await _collectionRepository.GetCollectionCardsAsync(
                userId, collection.Id, includeStatistics: true, ct);

            if (rawCards.Count == 0)
                throw new AllCardsStudiedException("");

            var cardsForStats = rawCards.Select(c => new Card
            {
                Id = c.CardId,
                TermId = c.TermId,
                DefinitionId = c.DefinitionId
            }).ToList();

            var statsDict = await _cardStatisticsRepository.GetDictionaryForCardsAsync(userId, cardsForStats, ct);

            var cardWithProgress = rawCards.Select((c, index) => new CardWithProgressResponse
            {
                Index = index,
                Card = MapToCardResponse(c),
                Progress = CalculateCardProgress(statsDict.GetValueOrDefault(c.CardId), c.MemorizationType)
            }).ToList();

            if (cardWithProgress.All(x => x.Progress.NextRepetitionAt > now))
                throw new AllCardsStudiedException("");

            var repeatedCards = new List<CardWithProgressResponse>();
            var newCards = new List<CardWithProgressResponse>();

            var dueCards = cardWithProgress
                .Where(x => x.Progress.NextRepetitionAt <= now && x.Progress.Status != CardProgressStatusType.New)
                .OrderBy(x => x.Progress.NextRepetitionAt);

            foreach (var card in dueCards)
            {
                if (sessionEnergy <= 0) break;
                repeatedCards.Add(card);
                sessionEnergy -= FsrsConstants.RepeatedCoefficient;
            }

            if (sessionEnergy > 0)
            {
                var availableNewCards = cardWithProgress
                    .Where(x => x.Progress.Status == CardProgressStatusType.New)
                    .ToArray();

                ArrayUtils.Shuffle(availableNewCards);

                foreach (var card in availableNewCards)
                {
                    if (sessionEnergy <= 0) break;
                    newCards.Add(card);
                    sessionEnergy -= FsrsConstants.NewCoefficient;
                }
            }

            var relearningCards = repeatedCards
                .Where(x => x.Progress.Status == CardProgressStatusType.Relearning)
                .ToList();

            newCards.AddRange(relearningCards);
            repeatedCards = repeatedCards
                .Where(x => x.Progress.Status != CardProgressStatusType.Relearning)
                .ToList();

            var teachingMethods = TeachingMethodUtils.CalculateTeachingMethods(repeatedCards.Concat(newCards).ToList());

            const int newCardsChunk = 3;
            const int repeatedCardsChunk = 4;

            int newIndex = 0, repeatedIndex = 0;
            var resultCards = new List<CardFsrsTeachingResponse>();

            while (newIndex < newCards.Count || repeatedIndex < repeatedCards.Count)
            {
                var newCardRange = newCards.Skip(newIndex).Take(newCardsChunk).ToList();
                var repeatedCardRange = repeatedCards.Skip(repeatedIndex).Take(repeatedCardsChunk).ToList();

                resultCards.AddRange(newCardRange.Select(x => GetCardFsrsTeaching(x, TeachingMethodsType.FlashCards)));
                resultCards.AddRange(repeatedCardRange.Select(x => GetCardFsrsTeaching(x, teachingMethods[x])));
                resultCards.AddRange(newCardRange.Select(x => GetCardFsrsTeaching(x, teachingMethods[x])));

                newIndex += newCardsChunk;
                repeatedIndex += repeatedCardsChunk;
            }

            return new FsrsSessionResponse
            {
                Queue = resultCards,
                AllCards = cardWithProgress.Select(x => x.Card).ToList()
            };
        }

        private static CardProgressResponse CalculateCardProgress(CardStatistics? stats, LearningMemorizationType memorizationType)
        {
            if (stats == null)
                return new CardProgressResponse();

            return new CardProgressResponse
            {
                Status = stats.Status,
                NextRepetitionAt = stats.Due,
                Stability = stats.Stability,
                Difficulty = stats.Difficulty,
                Percent = LearningMemorizationTypeHelper.CalculateProgressValue(stats.Stability, memorizationType)
            };
        }

        private async Task<Collection> GetCollectionAndTouchOpenedAtAsync(long userId, Guid collectionId, CancellationToken ct)
        {
            var collection = await _collectionRepository.GetByPublicIdWithSettingsAsync(collectionId, userId, ct);

            if (collection == null || !_privacyService.HasAccess(userId, collection))
                throw new EntityNotFoundException("Collection does not exist.");

            var existingSettings = collection.UserCollectionSettings.FirstOrDefault();
            if (existingSettings == null)
            {
                var newSettings = new UserCollectionSettings(userId, collection.Id);
                await _collectionRepository.AddUserCollectionSettingsAsync(newSettings, ct);
            }
            else
            {
                existingSettings.OpenedAt = DateTime.UtcNow;
            }

            return collection;
        }

        private static CardResponse MapToCardResponse(CollectionCardProjection c)
        {
            var isLanguage = c.TopicId == SystemTopicIds.Language;
            var fromLangCode = isLanguage ? AzureSpeechUtils.GetVoiceDetails(c.FromLanguage).LanguageCode : null;
            var toLangCode = isLanguage ? AzureSpeechUtils.GetVoiceDetails(c.ToLanguage).LanguageCode : null;

            return new CardResponse
            {
                Id = c.CardId,
                Term = c.Term,
                Definition = c.Definition,
                TermImageUrl = c.TermImageUrl,
                DefinitionImageUrl = c.DefinitionImageUrl,
                TermAudioUrl = c.CustomTermAudioUrl
                    ?? (fromLangCode != null
                        ? c.TermAudios.FirstOrDefault(a => a.SpeechLanguageCode == fromLangCode).Url
                        : null),
                DefinitionAudioUrl = c.CustomDefinitionAudioUrl
                    ?? (toLangCode != null
                        ? c.DefinitionAudios.FirstOrDefault(a => a.SpeechLanguageCode == toLangCode).Url
                        : null),
                IsCustomTermAudio = !string.IsNullOrEmpty(c.CustomTermAudioUrl),
                IsCustomDefinitionAudio = !string.IsNullOrEmpty(c.CustomDefinitionAudioUrl),
                TermWordCount = c.TermWordCount,
                DefinitionWordCount = c.DefinitionWordCount
            };
        }

        private static CardFsrsTeachingResponse GetCardFsrsTeaching(
            CardWithProgressResponse cardWithProgress,
            TeachingMethodsType teachingMethodsType)
        {
            return new CardFsrsTeachingResponse
            {
                Card = cardWithProgress.Card,
                Status = cardWithProgress.Progress.Status,
                TeachingMethod = teachingMethodsType
            };
        }

        #endregion
    }
}