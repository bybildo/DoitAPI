using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Topics.Reqests
{
    public record AddTopicRequest
    {
        [Required]
        public string Name { get; init; }
    }
}
