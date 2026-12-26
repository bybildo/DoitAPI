using Application.Interfaces.Events;
using Application.Interfaces.Repositories;
using Domain.Achievements;
using Domain.Events;

namespace Application.Achievement.Handlers
{
    public class PolyglotRule(ILessonRepository _lessonRepository) : IAchievementRule<LessonCreatedEvent>
    {
        public AchievementCodeType Code => AchievementCodeType.Polyglot;

        public async Task<int?> EvaluateProgressAsync(LessonCreatedEvent e, int currentProgress, CancellationToken ct)
        {
            if (e.LanguageDirection is null)
                return null;

            var languages = await _lessonRepository.GetDistinctLanguagesAsync(e.UserId, ct);

            if (!string.IsNullOrWhiteSpace(e.LanguageDirection.FromLanguage))
                languages.Add(e.LanguageDirection.FromLanguage.Trim());

            if (!string.IsNullOrWhiteSpace(e.LanguageDirection.ToLanguage))
                languages.Add(e.LanguageDirection.ToLanguage.Trim());

            return Math.Max(currentProgress, languages.Count);
        }
    }
}
