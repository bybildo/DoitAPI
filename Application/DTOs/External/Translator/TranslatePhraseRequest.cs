using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.External.Translator
{
    public record TranslatePhraseRequest
    {
        [Required]
        public string Phrase { get; init; }
        [Required]
        [MaxLength(2)]
        public string FromLanguage { get; init; }
        [Required]
        [MaxLength(2)]
        public string ToLanguage { get; init; }
    }
}
