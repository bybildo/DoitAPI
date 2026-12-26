using Application.Interfaces.Events;
using Domain.Achievements;
using Domain.Enums;
using Domain.Events;

namespace Application.Achievement.Rules
{
    public class OverchargedEnergyRule : IAchievementRule<EnergyUpdateEvent>
    {
        public AchievementCodeType Code => AchievementCodeType.OverchargedEnergy;

        public Task<int?> EvaluateProgressAsync(EnergyUpdateEvent e, int currentProgress, CancellationToken ct)
        {
            int energyInt = (int)Math.Floor(e.CurrentEnergy);
            return Task.FromResult<int?>(Math.Max(currentProgress, energyInt));
        }
    }
}
