using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Widgets.Requests
{
    public class VoteDailyPollRequest
    {
        [Required]
        [Range(1, 10)]
        public int OptionOrder { get; set; }
    }
}
