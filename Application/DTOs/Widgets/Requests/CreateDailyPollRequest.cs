using System.ComponentModel.DataAnnotations;
namespace Application.DTOs.Widgets.Requests

{
    public class CreateDailyPollRequest
    {
        public DateOnly? Date { get; set; }

        [Required]
        [MaxLength(300)]
        public string Question { get; set; } = null!;

        public Dictionary<string, string> QuestionTranslations { get; set; } = new();

        [Required]
        [MinLength(2)]
        public List<CreateDailyPollOptionRequest> Options { get; set; } = new();
    }

    public class CreateDailyPollOptionRequest
    {
        public int Order { get; set; }

        [Required]
        [MaxLength(150)]
        public string Text { get; set; } = null!;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public Dictionary<string, string> TextTranslations { get; set; } = new();
    }
}
