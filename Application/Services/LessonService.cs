using Application.DTOs.Lessons.Requests;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.ValueObjects;

namespace Application.Services
{
    public class LessonService : ILessonService
    {
        ILessonRepository _lessonRepository;
        IConceptRepository _conceptRepository;
        public LessonService(ILessonRepository lessonRepository, IConceptRepository conceptRepository)
        {
            _lessonRepository = lessonRepository;
            _conceptRepository = conceptRepository;
        }

        public async Task AddLessonAsync(AddLessonRequest lessonRequest)
        {
            List<Card> cards = new List<Card>(lessonRequest.Cards.Count);
            for (int i = 0; i < lessonRequest.Cards.Count; i++)
            {
                cards[i].TermId = await _conceptRepository.getConceptIdAsync(lessonRequest.Cards[i].Term);
                cards[i].DefinitionId = await _conceptRepository.getConceptIdAsync(lessonRequest.Cards[i].Definition);
            }

            //Topic Repo
            //Language Repo
        }
    }
}
