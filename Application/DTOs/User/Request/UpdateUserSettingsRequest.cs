namespace Application.DTOs.User.Request
{
    public record UpdateUserSettingsRequest
    {
        public double? DailyEnergy { get; init; }
        public bool? IsEnergyIgnoredAlways { get; init; }
        public bool? IsEnergyIgnoredToday { get; init; }
        public bool? IsShowNextSessionTime { get; init; }
    }
}
