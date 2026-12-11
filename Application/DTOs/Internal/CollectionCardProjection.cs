using Domain.Entities;
using Domain.Enums;

namespace Application.DTOs.Internal
{
    public class CollectionCardProjection
    {
        public long CardId { get; set; }
        public string? Term { get; set; }
        public long? TermId { get; set; }
        public string? Definition { get; set; }
        public long? DefinitionId { get; set; }
        public string? TermImageUrl { get; set; }
        public string? DefinitionImageUrl { get; set; }
        public int TermWordCount { get; set; }
        public int DefinitionWordCount { get; set; }
        public string? CustomTermAudioUrl { get; init; }
        public string? CustomDefinitionAudioUrl { get; init; }

        public long TopicId { get; set; }
        public string? FromLanguage { get; set; }
        public string? ToLanguage { get; set; }
        public List<(string SpeechLanguageCode, string Url)> TermAudios { get; set; } = [];
        public List<(string SpeechLanguageCode, string Url)> DefinitionAudios { get; set; } = [];
        public LearningMemorizationType MemorizationType { get; set; }

        public CardStatistics? Statistics { get; set; }
    }
}
