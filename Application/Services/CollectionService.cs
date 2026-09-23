using Application.DTOs.Collection.Request;
using Application.DTOs.Collection.Response;
using Application.DTOs.Lessons.Responses;
using Application.Interfaces.External;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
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
        private readonly IUnitOfWork _unitOfWork;

        public CollectionService(ICollectionRepository collectionRepository, ILessonRepository lessonRepository, IUnitOfWork unitOfWork, ILessonService lessonService)
        {
            _collectionRepository = collectionRepository;
            _lessonRepository = lessonRepository;
            _unitOfWork = unitOfWork;
            _lessonService = lessonService;
        }

        public async Task<Guid> AddCollectionAsync(long userId, AddCollectionRequest request, CancellationToken ct)
        {
            Collection? parentCollection = null;

            if (request.ParentId != null)
            {
                parentCollection = await _collectionRepository.GetByPublicIdAsync(request.ParentId.Value, ct);

                if (parentCollection == null || parentCollection.UserId != userId)
                    throw new EntityNotFoundException("Parent collection not found or access denied.");
            }

            var collection = new Collection(request.Title, request.Description, parentCollection)
            {
                UserId = userId
            };

            var id = await _collectionRepository.CreateAsync(collection, ct);
            await _unitOfWork.SaveChangesAsync();
            return id;
        }

        public async Task<Guid> AddToCollectionAsync(long userId, AddToCollectionRequest request, CancellationToken ct)
        {
            var collection = await _collectionRepository.GetByPublicIdAsync(request.CollectionId, ct);

            if (collection == null || collection.UserId != userId)
                throw new EntityNotFoundException("Collection not found or access denied.");

            if (request.CollectionIds.Any())
            {
                if (collection.Level > CollectionConstants.LastFolderLevelWithSubfolders)
                    throw new InvalidOperationException("This folder cannot contain subfolders.");

                var subCollections = await _collectionRepository.GetByPublicIdsWithChildAsync(request.CollectionIds, ct);

                foreach (var subCollection in subCollections)
                {
                    if (subCollection.UserId != userId && subCollection.PrivacyType != PrivacyType.Public)
                        throw new EntityNotFoundException("Subcollection not found.");

                    if (subCollection.ChildCollections.Any())
                        throw new InvalidOperationException("Subcollection cannot contain subfolders.");

                    var cloned = new Collection(subCollection.Title, subCollection.Description, collection)
                    {
                        UserId = userId,
                        PrivacyType = Domain.Enums.PrivacyType.Private
                    };

                    cloned.CollectionLessons = subCollection.CollectionLessons?.Select(cl => new CollectionLesson(cloned, cl.LessonId)).ToList() ?? new List<CollectionLesson>();

                    collection.ChildCollections.Add(cloned);
                }
            }

            if (request.LessonIds.Any())
            {
                var lessons = await _lessonRepository.GetLessonsByPublicIdsAsync(request.LessonIds, ct);

                if (lessons.Count != request.LessonIds.Count || lessons.Any(x => x.UserId != userId && x.Privacy != PrivacyType.Public))
                    throw new EntityNotFoundException("One of the lessons was not found.");

                foreach (var lesson in lessons)
                {
                    collection.CollectionLessons.Add(new CollectionLesson(collection, lesson.Id));
                }
            }

            await _unitOfWork.SaveChangesAsync();
            return collection.PublicId;
        }

        public async Task<CollectionResponse> GetCollectionAsync(long userId, Guid collectionId, CancellationToken ct)
        {
            var collection = await _collectionRepository.GetByPublicIdWithDetailsAsync(collectionId, ct);

            if (collection == null || (collection.UserId != userId && collection.PrivacyType != PrivacyType.Public))
                throw new EntityNotFoundException("Collection not found or access denied.");

            var allLessonIds = GetLessonIdsRecursive(collection).Distinct().ToList();

            var processedLessons = await _lessonService.GetLessonsShortListByIdsAsync(userId, allLessonIds, ct);
            var lessonDict = processedLessons.ToDictionary(l => l.Id);

            var mappingResult = MapCollectionRecursive(collection, lessonDict);
            return mappingResult.Response;
        }

        private List<Guid> GetLessonIdsRecursive(Collection collection)
        {
            var ids = new List<Guid>();

            if (collection.CollectionLessons != null)
                ids.AddRange(collection.CollectionLessons.Select(cl => cl.Lesson.PublicId));

            if (collection.ChildCollections != null)
            {
                foreach (var child in collection.ChildCollections)
                {
                    ids.AddRange(GetLessonIdsRecursive(child));
                }
            }

            return ids;
        }

        private CollectionMappingResult MapCollectionRecursive(Collection collection, Dictionary<Guid, LessonsShortListResponse> lessonDict)
        {
            var childResponses = new List<CollectionResponse>();
            int totalProgressSum = 0;
            int totalLessonsCount = 0;

            if (collection.ChildCollections != null)
            {
                foreach (var child in collection.ChildCollections)
                {
                    var childResult = MapCollectionRecursive(child, lessonDict);

                    childResponses.Add(childResult.Response);
                    totalProgressSum += childResult.TotalProgressSum;
                    totalLessonsCount += childResult.TotalLessonsCount;
                }
            }

            var lessons = new List<LessonsShortListResponse>();

            if (collection.CollectionLessons != null)
            {
                foreach (var cl in collection.CollectionLessons)
                {
                    if (lessonDict.TryGetValue(cl.Lesson.PublicId, out var lessonResponse))
                    {
                        lessons.Add(lessonResponse);
                        totalProgressSum += lessonResponse.Progress ?? 0;
                        totalLessonsCount++;
                    }
                }
            }

            var progress = totalLessonsCount > 0 ? (int)(totalProgressSum / totalLessonsCount) : 0;

            var response = new CollectionResponse
            {
                Id = collection.PublicId,
                Title = collection.Title,
                Description = collection.Description,
                ParentCollectionId = collection.ParentCollection?.PublicId,
                ChildCollections = childResponses,
                Lessons = lessons,
                Progress = progress
            };

            return new CollectionMappingResult
            {
                Response = response,
                TotalProgressSum = totalProgressSum,
                TotalLessonsCount = totalLessonsCount
            };
        }

        private class CollectionMappingResult
        {
            public CollectionResponse Response { get; set; }
            public int TotalProgressSum { get; set; }
            public int TotalLessonsCount { get; set; }
        }
    }
}