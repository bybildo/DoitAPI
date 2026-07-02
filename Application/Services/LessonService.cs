using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Services
{
    public class LessonService : ILessonService
    {
        ILessonRepository _lessonRepository;
        ICollocationRepository _collocationRepository;
        ITopicService _topicService;
        IUserRepository _userRepository;

        public LessonService(ILessonRepository lessonRepository, ICollocationRepository conceptRepository, ITopicService topicService, IUserRepository userRepository)
        {
            _lessonRepository = lessonRepository;
            _collocationRepository = conceptRepository;
            _topicService = topicService;
            _userRepository = userRepository;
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
    }
}
