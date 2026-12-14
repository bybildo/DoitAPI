using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.User.Response
{
    public record EntryUserInfoResponse
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; init; } = string.Empty;
        [Required]
        public int Streak { get; init; } = 3;
        public string? PictureUrl { get; set; }
        public double? MaxEnergy { get; init; }
        public double? CurrentEnergy { get; init; }
     }
}
