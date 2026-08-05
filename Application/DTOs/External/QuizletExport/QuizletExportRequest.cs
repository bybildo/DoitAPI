using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.External.QuizletExport
{
    public record QuizletExportRequest 
    {
        [Required]
        public string QuizletPath { get; init; }
    }
}
