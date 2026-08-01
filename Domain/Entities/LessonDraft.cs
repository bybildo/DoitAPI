using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Entities
{
    public class LessonDraft
    {
        public Guid Id { get; private set; }
        public long UserId { get; private set; }
        public User User { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public string? Topic { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? FromLanguage { get; set; }
        public string? ToLanguage { get; set; }
        public List<DraftCard>? Cards { get; set; }
        public PrivacyType Privacy { get; set; } = PrivacyType.Private;
        public List<string>? Tags { get; set; }

        private LessonDraft() { }

        public LessonDraft(long userId)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
            UserId = userId;
        }
    }
}
