using Application.DTOs.Lessons.Requests;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using Domain.ValueObjects;

namespace Application.Services
{
    public class LessonService : ILessonService
    {
        ILessonRepository _lessonRepository;
        IConceptRepository _conceptRepository;
        ITopicRepository _topicRepository;

        public LessonService(ILessonRepository lessonRepository, IConceptRepository conceptRepository, ITopicRepository topicRepository)
        {
            _lessonRepository = lessonRepository;
            _conceptRepository = conceptRepository;
            _topicRepository = topicRepository;
        }

        public async Task<Guid> AddAsync(AddLessonRequest lessonRequest)
        {
            Guid userId = Guid.NewGuid();

            int? topicId = await _topicRepository.GetTopicIdAsync(lessonRequest.Topic);
            if (topicId == null)
                throw new EntityCreationException(DomainErrors.TopicDoesNotExist);

            if (topicId == SystemTopicIds.Language && (!SupportedLanguages.IsSupported(lessonRequest.FromLanguage) || !SupportedLanguages.IsSupported(lessonRequest.ToLanguage)))
                throw new EntityCreationException(DomainErrors.LanguageNotSupported);

            var cards = new List<Card>();
            foreach (var cardDto in lessonRequest.Cards)
            {
                Guid termId = await _conceptRepository.GetIdAsync(cardDto.Term);
                Guid definitionId = await _conceptRepository.GetIdAsync(cardDto.Definition);

                cards.Add(new Card(termId, definitionId));
            }

            var lesson = new Lesson(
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
