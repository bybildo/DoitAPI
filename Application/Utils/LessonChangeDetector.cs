using Domain.Entities;
using Domain.Enums;

namespace Application.Utils
{
    public class LessonChangeDetector
    {
        private readonly string _title;
        private readonly string _description;
        private readonly int _topicId;
        private readonly PrivacyType _privacy;
        private readonly string? _password;
        private readonly string _imageUrl;
        private readonly string? _fromLanguage;
        private readonly string? _toLanguage;
        private readonly HashSet<long> _tagIds;
        private readonly HashSet<long> _accessUserIds;
        private readonly List<CardSnapshot> _cards;

        private readonly record struct CardSnapshot(
            long? TermId,
            long? DefinitionId,
            string? TermImageUrl,
            string? DefinitionImageUrl
        );

        private LessonChangeDetector(Lesson lesson)
        {
            _title = lesson.Title;
            _description = lesson.Description;
            _topicId = lesson.TopicId;
            _privacy = lesson.Privacy;
            _password = lesson.Password;
            _imageUrl = lesson.ImageUrl ?? string.Empty;
            _fromLanguage = lesson.LanguageDirection?.FromLanguage;
            _toLanguage = lesson.LanguageDirection?.ToLanguage;
            _tagIds = lesson.LessonTags.Select(t => t.TagId).ToHashSet();
            _accessUserIds = lesson.UserLessonAccess.Select(a => a.UserId).ToHashSet();
            _cards = GetCardSnapshots(lesson.Cards);
        }

        public static LessonChangeDetector Capture(Lesson lesson) => new(lesson);

        public bool IsOnlyTitleChanged(Lesson updatedLesson, IEnumerable<long>? updatedAccessUserIds = null)
        {
            if (string.Equals(_title, updatedLesson.Title, StringComparison.Ordinal))
                return false;

            if (!string.Equals(_description, updatedLesson.Description, StringComparison.Ordinal) ||
                _topicId != updatedLesson.TopicId ||
                _privacy != updatedLesson.Privacy ||
                !string.Equals(_password, updatedLesson.Password, StringComparison.Ordinal) ||
                !string.Equals(_imageUrl, updatedLesson.ImageUrl ?? string.Empty, StringComparison.Ordinal) ||
                !string.Equals(_fromLanguage, updatedLesson.LanguageDirection?.FromLanguage, StringComparison.Ordinal) ||
                !string.Equals(_toLanguage, updatedLesson.LanguageDirection?.ToLanguage, StringComparison.Ordinal))
            {
                return false;
            }

            var currentTagIds = updatedLesson.LessonTags.Select(t => t.TagId).ToHashSet();
            if (!_tagIds.SetEquals(currentTagIds))
                return false;

            var currentCards = GetCardSnapshots(updatedLesson.Cards);
            if (!_cards.SequenceEqual(currentCards))
                return false;

            if (updatedLesson.Privacy == PrivacyType.ByUsername && updatedAccessUserIds is not null)
            {
                if (!_accessUserIds.SetEquals(updatedAccessUserIds))
                    return false;
            }

            return true;
        }

        private static List<CardSnapshot> GetCardSnapshots(IEnumerable<Card> cards) =>
            cards.OrderBy(c => c.Index)
                 .Select(c => new CardSnapshot(c.TermId, c.DefinitionId, c.TermImageUrl, c.DefinitionImageUrl))
                 .ToList();
    }
}
