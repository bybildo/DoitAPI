using System.ComponentModel.DataAnnotations;

namespace Domain.ValueObjects
{
    public class DraftCard
    {
        public string? Term { get; set; }
        public string? TermImageUrl { get; set; }
        public string? Definition { get; set; }
        public string? DefinitionImageUrl { get; set; }
    }
}
