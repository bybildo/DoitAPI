using Application.Interfaces.Events;
using Domain.Achievements;
using Domain.Events;

namespace Application.Achievement.Rules
{
    public class NetworkExplorerRule : IAchievementRule<NetworkManipulationEvent>
    {
        public AchievementCodeType Code => AchievementCodeType.NetworkExplorer;

        public Task<int?> EvaluateProgressAsync(NetworkManipulationEvent e, int currentProgress, CancellationToken ct)
        {
            return Task.FromResult<int?>(currentProgress + 1);
        }
    }
}
