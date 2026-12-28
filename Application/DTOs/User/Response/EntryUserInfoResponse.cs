using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.User.Response
{
    public record EntryUserInfoResponse
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; init; } = string.Empty;
        public string? PictureUrl { get; set; }
        public double? MaxEnergy { get; init; }
        public double? CurrentEnergy { get; init; }

        public int? Streak { get; init; }
        public FlameStatus? FlameStatus { get; init; }
        public bool WasYesterdayFrozen { get; init; }

        public int MessageCount { get; init; }
    }
}
