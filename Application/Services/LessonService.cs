using Application.DTOs.Lessons.Requests;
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

        public LessonService(ILessonRepository lessonRepository, ICollocationRepository conceptRepository, ITopicService topicService)
        {
            _lessonRepository = lessonRepository;
            _collocationRepository = conceptRepository;
            _topicService = topicService;
        }

        public async Task<Guid> AddAsync(AddLessonRequest lessonRequest)
        {
            Guid userId = Guid.Parse("123e4567-e89b-12d3-a456-426614174000");
            Guid lessonId = Guid.NewGuid();

            int? topicId = await _topicService.GetTopicIdAsync(lessonRequest.Topic);
            if (topicId == null)
                throw new EntityCreationException(DomainErrors.TopicDoesNotExist);

            if (topicId == SystemTopicIds.Language && (!SupportedLanguages.IsSupported(lessonRequest.FromLanguage) || !SupportedLanguages.IsSupported(lessonRequest.ToLanguage)))
                throw new EntityCreationException(DomainErrors.LanguageNotSupported);

            var allUniqueTexts = lessonRequest.Cards
                .SelectMany(x => new[] { x.Term, x.Definition })
                .Distinct()
                .ToList();

            var idMap = await _collocationRepository.GetOrCreateMapIdsAsync(allUniqueTexts);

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

            return await _lessonRepository.AddAsync(lesson);
        }
    }
}
