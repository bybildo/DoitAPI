using Application.DTOs.Cards.Responses;
using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Services
{
    public class LessonService : ILessonService
    {
        ILessonRepository _lessonRepository;
        ICollocationRepository _collocationRepository;
        ITopicService _topicService;
        IUserRepository _userRepository;
        ICardRepository _cardRepository;

        public LessonService(ILessonRepository lessonRepository, ICollocationRepository conceptRepository, ITopicService topicService, IUserRepository userRepository, ICardRepository cardRepository)
        {
            _lessonRepository = lessonRepository;
            _collocationRepository = conceptRepository;
            _topicService = topicService;
            _userRepository = userRepository;
            _cardRepository = cardRepository;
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

            Guid lessonId = Guid.NewGuid();
            var idMap = await _collocationRepository.GetOrCreateMapIdsAsync(allUniqueTexts, ct);

            var cards = lessonRequest.Cards.Select(c =>
                new Card(lessonId, idMap[c.Term], idMap[c.Definition]))
                .ToList();

            var lesson = new Lesson(
                lessonId,
                userId,
                lessonRequest.Title,
                lessonRequest.Description,
                topicId.Value,
                cards,
                lessonRequest.FromLanguage,
                lessonRequest.ToLanguage
            );

            return await _lessonRepository.AddAsync(lesson, ct);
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

            List<TeachingMethodsType> teachingMethods = new() { TeachingMethodsType.FlashCards };

            List<string> tags = new() { lesson.Topic.Name, };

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
                Progress = 0,
                Tags = tags,
                Cards = lesson.Cards.Select((c, index) => new CardWithProgressResponse()
                {
                    Index = index,
                    Card = new CardResponse()
                    {
                        Id = c.Id,
                        Term = c.Term.Text,
                        Definition = c.Definition.Text
                    }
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
