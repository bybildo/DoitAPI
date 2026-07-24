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

        public async Task<Guid> AddAsync(Guid userId, AddLessonRequest lessonRequest, CancellationToken ct)
        {
            if (!await _userRepository.IsExistByIdAsync(userId, ct))
                throw new EntityCreationException(DomainErrors.UserDoesNotExist);

            int? topicId = await _topicService.GetTopicIdAsync(lessonRequest.Topic, ct);
            if (topicId == null)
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

            Guid lessonId = Guid.NewGuid();

            var cards = lessonRequest.Cards.Select(c => new Card(lessonId, collocationMap[c.Term].Id, collocationMap[c.Definition].Id)).ToList();
            var lessonTags = tags.Select(t => new LessonTag(lessonId, t)).ToList();

            var lesson = new Lesson(
                lessonId,
                userId,
                lessonRequest.Title,
                lessonRequest.Description,
                topicId.Value,
                cards,
                lessonRequest.FromLanguage,
                lessonRequest.ToLanguage,
                lessonTags
            )
            {
                Privacy = lessonRequest.Privacy,
            };

            Console.WriteLine(lessonRequest.Privacy);
            Console.WriteLine(lesson.Privacy);

            await _lessonRepository.AddAsync(lesson, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return lesson.Id;
        }

        public async Task<List<LessonsShortListResponse>> GetLessonsShortListByUserIdAsync(Guid userId, int? limit, CancellationToken ct)
        {
            var lessons = await _lessonRepository.GetListByUserIdAsync(userId, limit, ct);

            if (lessons.Count == 0)
                return new List<LessonsShortListResponse>();

            List<LessonsShortListResponse> lessonsShortResponses = lessons.Select(x => new LessonsShortListResponse()
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                Topic = x.Topic.Name,
                CardsCount = x.Cards.Count
            }).ToList();

            return lessonsShortResponses;
        }

        public async Task<LessonResponse> GetLessonByIdAsync(Guid userId, Guid lessonId, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByIdAsync(lessonId, ct);

            if (lesson == null)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var cardsIds = lesson.Cards.Select(x => x.Id).ToList();
            var cardsStatisticsDict = await _cardStatisticsRepository.GetDictionaryByCardsIdsAsync(userId, cardsIds, ct);

            var progress = LearningMemorizationTypeHelper.CalculateProgressValue(cardsStatisticsDict.Values.Select(x => x.Stability).ToList(), LearningMemorizationType.Quick);

            List<TeachingMethodsType> teachingMethods = new() { TeachingMethodsType.FlashCards, TeachingMethodsType.Choosing, TeachingMethodsType.Writing };

            List<string> tags = new() { lesson.Topic.Name };
            tags.AddRange(lesson.LessonTags.Select(x => x.Tag.Text).ToList());

            var lessonResponse = new LessonResponse()
            {
                Id = lesson.Id,
                AuthorId = lesson.UserId,
                Title = lesson.Title,
                Description = lesson.Description,
                AuthorName = lesson.User.Id == userId ? "You" : lesson.User.Name,
                AuthorAvatar = lesson.User.PictureUrl,
                TeachingMethods = teachingMethods,
                CreatedAt = lesson.CreatedAt,
                LastRepetitionAt = null,
                Privacy = PrivacyType.Public,
                Progress = progress,
                Tags = tags,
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
                        Stability = cardsStatisticsDict[c.Id].Stability
                    } : new()
                }).ToArray(),
            };

            return lessonResponse;
        }

        public async Task<List<CardResponse>> GetCardsByLessonIdAsync(Guid userId, Guid lessonId, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByIdAsyncWithCards(lessonId, ct);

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
    }
}
