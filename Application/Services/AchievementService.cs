using Application.Achievement;
using Application.DTOs.Achievements.Responses;
using Application.Interfaces.Events;
using Application.Interfaces.Internal;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Achievements;
using Domain.Entities;
using Domain.Events;

namespace Application.Services
{
    public class AchievementService : IAchievementService
    {
        private readonly IUserAchievementRepository _userAchievementRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDomainEventPublisher _domainEventPublisher;
        private readonly AchievementNotificationContext _achievementNotificationContext;

        public AchievementService(IUserAchievementRepository userAchievementRepository, IUnitOfWork unitOfWork, IDomainEventPublisher domainEventPublisher, 
            AchievementNotificationContext achievementNotificationContext)
        {
            _userAchievementRepository = userAchievementRepository;
            _unitOfWork = unitOfWork;
            _domainEventPublisher = domainEventPublisher;
            _achievementNotificationContext = achievementNotificationContext;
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

        public async Task UnlockClientAchievementAsync(long userId, AchievementCodeType code, CancellationToken ct)
        {
            if (!AchievementRegistry.All.TryGetValue(code, out var def) || !def.AllowClientUnlocking)
                throw new InvalidOperationException($"Achievement '{code}' cannot be triggered from the client.");

            var existing = await _userAchievementRepository.GetByUserAndCodeAsync(userId, code, ct);
            if (existing is not null)
                return;

            var newAchievement = new UserAchievement
            {
                UserId = userId,
                Code = code,
                CurrentProgress = 1,
                UnlockedLevel = 1,
                LastUnlockedAt = DateTime.UtcNow
            };

            await _userAchievementRepository.AddAsync(newAchievement, ct);
            await _unitOfWork.SaveChangesAsync();

            _achievementNotificationContext.Add(code, level: 1, def.IsSecret);
        }
    }
}
