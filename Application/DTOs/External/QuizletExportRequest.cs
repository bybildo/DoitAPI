using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.External
{
    public record QuizletExportRequest 
    {
        [Required]
        public string QuizletPath { get; init; }
    }
}
