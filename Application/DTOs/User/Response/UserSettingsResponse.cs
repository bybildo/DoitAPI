using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.User.Response
{
    public record UserSettingsResponse
    {
          [Required] public double DailyEnergy { get; init; }
          [Required] public double CurrentEnergy { get; init; }
          [Required] public bool IsEnergyIgnoredAlways { get; init; }
          [Required] public bool IsEnergyIgnoredToday { get; init; }
          [Required] public bool IsShowNextSessionTime { get; init; }
    }
}
