using Application.DTOs.Cards.Responses;
using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
using Application.Interfaces.External;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Infrastructure.Persistence.Repositories;

namespace Application.Services
{
    public class LessonService : ILessonService
    {
        ILessonRepository _lessonRepository;
        ICollocationRepository _collocationRepository;
        ITopicService _topicService;
        ICardStatisticsRepository _cardStatisticsRepository;
        IUserRepository _userRepository;
        IUnitOfWork _unitOfWork;
        ITagRepository _tagRepository;

        public LessonService(ILessonRepository lessonRepository, ICollocationRepository conceptRepository, ITopicService topicService, IUserRepository userRepository,
            ICardStatisticsRepository cardStatisticsRepository, IUnitOfWork unitOfWork, ITagRepository tagRepository)
        {
            _lessonRepository = lessonRepository;
            _collocationRepository = conceptRepository;
            _topicService = topicService;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _cardStatisticsRepository = cardStatisticsRepository;
            _userRepository = userRepository;
            _tagRepository = tagRepository;
        }

        public async Task<Guid> AddAsync(long userId, AddLessonRequest lessonRequest, CancellationToken ct)
        {
            if (!await _userRepository.IsExistByIdAsync(userId, ct))
                throw new EntityCreationException(DomainErrors.UserDoesNotExist);

            var topic = await _topicService.GetTopicByNameAsync(lessonRequest.Topic, ct);
            if (topic == null)
                throw new EntityCreationException(DomainErrors.TopicDoesNotExist);

            var allUniqueTexts = lessonRequest.Cards
                .SelectMany(x => new[] { x.Term, x.Definition })
                .Distinct()
                .ToList();

            var collocationMap = await _collocationRepository.GetOrCreateMapIdsAsync(allUniqueTexts, ct);

            if (collocationMap.Values.Any(c => c.Id == 0))
            {
                await _unitOfWork.SaveChangesAsync(ct);
            }

            var normalizedTags = lessonRequest.Tags.Select(x => StringUtils.GetNormilizedTag(x)).Where(x => x.Length >= LessonConstants.MinTagTextLength && x.Length <= LessonConstants.MaxTagTextLength).ToList();
            var tags = await _tagRepository.GetOrCreateIdsAsync(normalizedTags, ct);

            topic.AddUses();
            collocationMap.Values.ToList().ForEach(x => x.AddUses());
            tags.ToList().ForEach(x => x.AddUses());

            Guid lessonId = Guid.NewGuid();

            var cards = lessonRequest.Cards.Select(c => new Card(collocationMap[c.Term].Id, collocationMap[c.Definition].Id)).ToList();
            var lessonTags = tags.Select(t => new LessonTag(t)).ToList();

            var lesson = new Lesson(
                lessonId,
                userId,
                lessonRequest.Title,
                lessonRequest.Description,
                topic.Id,
                cards,
                lessonRequest.FromLanguage,
                lessonRequest.ToLanguage,
                lessonTags
            )
            {
                Privacy = lessonRequest.Privacy,
            };

            cards.ForEach(c => c.Lesson = lesson);
            lessonTags.ForEach(t => t.Lesson = lesson);

            await _lessonRepository.AddAsync(lesson, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return lesson.PublicId;
        }

        public async Task<List<LessonsShortListResponse>> GetLessonsShortListByUserIdAsync(long userId, int? limit, CancellationToken ct)
        {
            var lessons = await _lessonRepository.GetListByUserIdAsync(userId, limit, ct);

            if (lessons.Count == 0)
                return new List<LessonsShortListResponse>();

            var allCardIds = lessons.SelectMany(l => l.Cards.Select(c => c.Id)).ToList();
            var cardsStatisticsDict = await _cardStatisticsRepository.GetStabilityDictionaryByCardsIdsAsync(userId, allCardIds, ct);

            List<LessonsShortListResponse> lessonsShortResponses = lessons.Select(x =>
            {
                var memorizationType = x.UserLessonSettings.FirstOrDefault()?.MemorizationType ?? LearningMemorizationType.Standard;
               
                var lessonStabilities = new List<double>(x.Cards.Count);
                foreach (var card in x.Cards)
                    if (cardsStatisticsDict.TryGetValue(card.Id, out var stability))
                        lessonStabilities.Add(stability);

                var progress = LearningMemorizationTypeHelper.CalculateProgressValue(lessonStabilities, memorizationType);

                return
                new LessonsShortListResponse()
                {
                    Id = x.PublicId,
                    Title = x.Title,
                    Description = x.Description,
                    Topic = x.Topic.Name,
                    CardsCount = x.Cards.Count,
                    Progress = progress
                };
            }).ToList();

            return lessonsShortResponses;
        }

        public async Task<LessonResponse> GetLessonByIdAsync(long userId, Guid lessonId, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicIdAsyncWithDetails(userId, lessonId, ct);

            if (lesson == null)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist); 

            var cardsIds = lesson.Cards.Select(x => x.Id).ToList();
            var cardsStatisticsDict = await _cardStatisticsRepository.GetDictionaryByCardsIdsAsync(userId, cardsIds, ct);

            var memorizationType = lesson.UserLessonSettings.FirstOrDefault()?.MemorizationType ?? LearningMemorizationType.Standard;

            var cardsProgressDict = new Dictionary<long, int>(lesson.Cards.Count);
            foreach (var card in lesson.Cards)
                if (cardsStatisticsDict.TryGetValue(card.Id, out var stats))
                    cardsProgressDict.Add(card.Id, LearningMemorizationTypeHelper.CalculateProgressValue(stats.Stability, memorizationType));

            List<TeachingMethodsType> teachingMethods = new() { TeachingMethodsType.FlashCards, TeachingMethodsType.Choosing, TeachingMethodsType.Writing };

            List<string> tags = new() { lesson.Topic.Name };
            tags.AddRange(lesson.LessonTags.Select(x => x.Tag.Text).ToList());

            var lessonResponse = new LessonResponse()
            {
                Id = lesson.PublicId,
                AuthorId = lesson.User.PublicId,
                Title = lesson.Title,
                Description = lesson.Description,
                AuthorName = lesson.User.Id == userId ? "You" : lesson.User.Name,
                AuthorAvatar = lesson.User.PictureUrl,
                TeachingMethods = teachingMethods,
                CreatedAt = lesson.CreatedAt,
                LastRepetitionAt = null,
                Privacy = lesson.Privacy,
                Progress = lesson.Cards.Count > 0 ? cardsProgressDict.Values.Sum() / lesson.Cards.Count : 0,
                Tags = tags,
                MemorizationType = memorizationType,
                Cards = lesson.Cards.Select((c, index) => new CardWithProgressResponse()
                {
                    Index = index,
                    Card = new CardResponse()
                    {
                        Id = c.Id,
                        Term = c.Term.Text,
                        Definition = c.Definition.Text
                    },
                    Progress = cardsStatisticsDict.ContainsKey(c.Id) ? new()
                    {
                        Status = cardsStatisticsDict[c.Id].Status,
                        NextRepetitionAt = cardsStatisticsDict[c.Id].Due,
                        Stability = cardsStatisticsDict[c.Id].Stability,
                        Percent = cardsProgressDict[c.Id]
                    } : new()
                }).ToArray(),
            };

            return lessonResponse;
        }

        public async Task<List<CardResponse>> GetCardsByLessonIdAsync(long userId, Guid lessonId, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicIdAsyncWithCards(lessonId, ct);

            if (lesson == null)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var cards = lesson.Cards
                .Select(card => new CardResponse()
                {
                    Id = card.Id,
                    Term = card.Term.Text,
                    Definition = card.Definition.Text
                })
               .ToList();

            return cards;
        }

        public async Task AddLessonMemorizationAsync(long userId, UpdateLearningMemorizationRequest request, CancellationToken ct)
        { 
            var lesson = await _lessonRepository.GetByPublicIdAsync(request.LessonId, ct);

            if (lesson == null)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var userLessonSettings = new UserLessonSettings(userId, lesson.Id, request.MemorizationType);

            if (request.MemorizationType != LearningMemorizationType.Standard)
                await _lessonRepository.AddOrUpdateMemorizationAsync(userLessonSettings, ct);
            else
                await _lessonRepository.RemoveMemorizationAsync(userLessonSettings, ct);

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
