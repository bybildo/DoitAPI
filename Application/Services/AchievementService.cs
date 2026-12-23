using Application.DTOs.Achievements.Responses;
using Application.Interfaces.Events;
using Application.Interfaces.External;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Achievements;
using Domain.Events;

namespace Application.Services
{
    public class AchievementService : IAchievementService
    {
        private readonly IUserAchievementRepository _userAchievementRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDomainEventPublisher _domainEventPublisher;

        public AchievementService(IUserAchievementRepository userAchievementRepository, IUnitOfWork unitOfWork, IDomainEventPublisher domainEventPublisher)
        {
            _userAchievementRepository = userAchievementRepository;
            _unitOfWork = unitOfWork;
            _domainEventPublisher = domainEventPublisher;
        }

        public async Task<List<UserAchievementResponse>> GetUserAchievementsAsync(long userId, bool isSecretUsed, CancellationToken ct)
        {
            var userAchievements = await _userAchievementRepository.GetAllByUserAsync(userId, ct);
            var progressMap = userAchievements.ToDictionary(x => x.Code);

            var result = new List<UserAchievementResponse>(AchievementRegistry.All.Count);

            foreach (var (code, def) in AchievementRegistry.All)
            {
                progressMap.TryGetValue(code, out var userAch);

                int currentProgress = userAch?.CurrentProgress ?? 0;
                int unlockedLevel = userAch?.UnlockedLevel ?? 0;
                bool isUnlocked = unlockedLevel > 0;

                if (def.IsSecret && !isUnlocked)
                {
                    result.Add(new UserAchievementResponse()
                    {
                        Code = null,
                        Category = def.Category,
                        IsSecret = true,
                        IsUnlocked = false,
                        CurrentProgress = 0,
                        UnlockedLevel = 0,
                        MaxLevel = def.MaxLevel,
                        NextThreshold = null,
                        Thresholds = [],
                        LastUnlockedAt = null
                    });
                    continue;
                }


                int? nextThreshold = unlockedLevel < def.MaxLevel ? def.Thresholds[unlockedLevel] : null;

                result.Add(new UserAchievementResponse()
                {
                    Code = code,
                    Category = def.Category,
                    IsSecret = def.IsSecret,
                    IsUnlocked = isUnlocked,
                    CurrentProgress = currentProgress,
                    UnlockedLevel = unlockedLevel,
                    MaxLevel = def.MaxLevel,
                    NextThreshold = nextThreshold,
                    Thresholds = def.Thresholds,
                    LastUnlockedAt = userAch?.LastUnlockedAt
                });
            }

            if (isSecretUsed)
            {
                await _domainEventPublisher.PublishAsync(new NetworkManipulationEvent(userId), ct);
                await _unitOfWork.SaveChangesAsync();
            }

            return result;
        }
    }
}
