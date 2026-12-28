using Application.DTOs.Internal;
using Application.DTOs.Search.Requests;
using Application.DTOs.User.Request;
using Application.DTOs.User.Response;
using Application.DTOs.Users.Responses;
using Application.Interfaces.Internal;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserAuthRepository _userAuthRepository;
        private IUserTimezoneContext _timezoneContext;
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUserRepository userService, IUnitOfWork unitOfWork, IUserAuthRepository userAuthRepository, IUserTimezoneContext timezoneContext    )
        {
            _userRepository = userService;
            _unitOfWork = unitOfWork;
            _userAuthRepository = userAuthRepository;
            _timezoneContext = timezoneContext;
        }

        #region User
        public async Task<MyUserInfoResponse> GetMyUserInfoAsync(long userId, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

            return new MyUserInfoResponse()
            {
                Name = user.Name,
                Username = user.Username,
                Email = user.Email,
                ImageUrl = user.PictureUrl
            };
        }

        public async Task<EntryUserInfoResponse> GetUserEntryInfoAsync(long userId, CancellationToken cancellationToken)
        {
            var today = TimezoneUtils.GetUserLocalDate(DateTime.UtcNow, _timezoneContext.TimezoneId);
            var (user, unreadCount) = await _userRepository.GetByIdWithSettingsAndActivityAndMessageCountAsync(userId, today, cancellationToken);

            if (user == null)
                throw new Exception(DomainErrors.UserDoesNotExist);

            var settings = user.UserSettings;
            bool isEnergyIgnored = settings?.IsEnergyIgnored ?? false;

            double? currentEnergy = null;
            double? maxEnergy = null;

            if (settings != null && !isEnergyIgnored)
            {
                currentEnergy = settings.GetActualCurrentEnergy(today);
                maxEnergy = settings.DailyEnergy;
            }

            var streak = StreakHelper.ValidateAndGetEntryState(settings, user.UserActivities, today);

            if (streak.FrozenActivities.Count > 0)
            {
                await _userRepository.AddUserActivitiesAsync(streak.FrozenActivities, cancellationToken);
            }

            if (streak.IsChanged)
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            return new EntryUserInfoResponse
            {
                Name = user.Name,
                Id = user.PublicId,
                PictureUrl = user.PictureUrl,
                CurrentEnergy = currentEnergy,
                MaxEnergy = maxEnergy,
                Streak = streak.CurrentStreak,
                FlameStatus = streak.TodayFlameStatus,
                WasYesterdayFrozen = streak.WasYesterdayFrozen,
                MessageCount = unreadCount
            };
        }

        public async Task<ProfileUserInfoResponse> GetProfileUserInfoAsync(Guid publicUserId, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByPublicIdAsync(publicUserId, cancellationToken);

            if (user == null)
                throw new Exception(DomainErrors.UserDoesNotExist);

            return new ProfileUserInfoResponse()
            {
                Id = user.PublicId,
                Name = user.Name,
                Username = user.Username,
                ImageUrl = user.PictureUrl
            };
        }

        public async Task<List<ShortUserInfoResponse>> GetUsersBySearchRequestAsync(long userId, SearchRequest request, CancellationToken cancellationToken)
        {
            var users = await _userRepository.GetBySearchRequestAsync(userId, request, cancellationToken);
            return users.Select(x => new ShortUserInfoResponse()
            {
                Id = x.PublicId.ToString(),
                Name = x.Name,
                Username = x.Username,
                PictureUrl = x.PictureUrl
            }).ToList();
        }
        public async Task<long> CreateUser(CreateUserRequest request, CancellationToken ct)
        {
            var user = new User(request.Email, request.Username, request.Name, request.ImageUrl);
            await _userAuthRepository.AddAsync(user, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return user.Id;
        }

        public async Task<bool> IsUsernameValidAsync(string username, CancellationToken cancellationToken)
        {
            var usernameTaken = await _userRepository.IsUsernameTakenAsync(username, cancellationToken);
            return !usernameTaken;
        }

        #endregion

        #region Update
        public async Task UpdateNameAsync(long userId, UpdateNameRequest request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

            if (user == null)
                throw new Exception(DomainErrors.UserDoesNotExist);

            var normalizedName = StringUtils.GetNormalizedName(request.Name);
            user.Name = normalizedName;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateUsernameAsync(long userId, UpdateUsernameRequest request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

            if (user == null)
                throw new Exception(DomainErrors.UserDoesNotExist);

            var normalizedUsername = StringUtils.GetNormalizedUserName(request.Username);

            if (request.Username != normalizedUsername)
                throw new Exception(DomainErrors.UserNameNotValid);

            if (user.Username == request.Username)
                return;

            user.Username = normalizedUsername;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateImageAsync(long userId, string imageUrl, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

            if (user == null)
                throw new Exception(DomainErrors.UserDoesNotExist);

            user.PictureUrl = imageUrl;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        #endregion

        #region UserSetting
        public async Task UpdateUserSettingAsync(long userId, UpdateUserSettingsRequest request, CancellationToken ct)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var (userSetting, userActivity) = await _userRepository.GetUserSettingsAndDailyActivityAsync(userId, today, ct);

            if (userSetting == null)
            {
                userSetting = new UserSettings(userId, FsrsConstants.DefaultDailyEnergy)
                {
                    EnergyUpdatedAt = today
                };
                await _userRepository.AddUserSettingsAsync(userSetting, ct);
            }
            else
            {
                userSetting.ResetDailyEnergyIfNeeded(today);
            }

            if (request.DailyEnergy.HasValue)
            {
                if (request.DailyEnergy.Value <= 0)
                    throw new EntityCreationException("DailyEnergy must be greater than 0.");

                if (userSetting.DailyEnergy != request.DailyEnergy.Value)
                {
                    userSetting.DailyEnergy = request.DailyEnergy.Value;

                    if (userActivity == null)
                        await _userRepository.AddUserActivityAsync(new UserActivity(userId, today) { EnergyGoal = request.DailyEnergy.Value }, ct);
                    else
                        userActivity.EnergyGoal = request.DailyEnergy.Value;
                }
            }

            if (request.IsEnergyIgnoredAlways.HasValue)
                userSetting.IsEnergyIgnoredAlways = request.IsEnergyIgnoredAlways.Value;

            if (request.IsEnergyIgnoredToday.HasValue)
            {
                userSetting.IsEnergyIgnoredToday = request.IsEnergyIgnoredToday.Value;
                userSetting.EnergyUpdatedAt = today;
            }

            if (request.IsShowNextSessionTime.HasValue)
                userSetting.IsShowTimeNextSession = request.IsShowNextSessionTime.Value;

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task<UserSettingsResponse> GetUserSettingAsync(long userId, CancellationToken ct)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var userSetting = await _userRepository.GetUserSettingsAsync(userId, ct);

            if (userSetting == null)
            {
                return new UserSettingsResponse
                {
                    DailyEnergy = FsrsConstants.DefaultDailyEnergy,
                    CurrentEnergy = 0,
                    IsEnergyIgnoredAlways = false,
                    IsEnergyIgnoredToday = false,
                    IsShowNextSessionTime = true,
                };
            }

            bool isIgnoredToday = userSetting.EnergyUpdatedAt == today && userSetting.IsEnergyIgnoredToday;

            return new UserSettingsResponse
            {
                DailyEnergy = userSetting.DailyEnergy,
                CurrentEnergy = userSetting.GetActualCurrentEnergy(today),
                IsEnergyIgnoredAlways = userSetting.IsEnergyIgnoredAlways,
                IsEnergyIgnoredToday = isIgnoredToday,
                IsShowNextSessionTime = userSetting.IsShowTimeNextSession
            };
        }
        #endregion

        #region Streak
        public async Task<FlameToolbarResponse> GetToolbarStreakResponse(long userId, CancellationToken ct)
        {
            var today = TimezoneUtils.GetUserLocalDate(DateTime.UtcNow, _timezoneContext.TimezoneId);
            int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
            var monday = today.AddDays(-daysSinceMonday);

            var (settings, weekActivities) = await _userRepository.GetSettingsAndActivitiesRangeAsync(userId, monday, today, ct);

            return StreakHelper.BuildToolbarResponse(settings, weekActivities, today);
        }

        public async Task<FlameProfileResponse> GetProfileStreakResponse(long userId, Guid? publicTargetId, CancellationToken ct)
        {
            long targetId = userId;

            if (publicTargetId.HasValue)
            {
                var resolvedId = await _userRepository.GetIdByPublicIdAsync(publicTargetId.Value, ct);
                if (resolvedId == null)
                    throw new Exception(DomainErrors.UserDoesNotExist);

                targetId = resolvedId.Value;
            }

            bool includeCalendar = targetId == userId;

            var today = TimezoneUtils.GetUserLocalDate(DateTime.UtcNow, _timezoneContext.TimezoneId);
            var firstDay = new DateOnly(today.Year, today.Month, 1);
            var lastDay = firstDay.AddMonths(1).AddDays(-1);

            var settings = await _userRepository.GetUserSettingsAsync(targetId, ct);

            Dictionary<FlameStatus, int> totalTypes = [];
            if (settings != null && settings.CurrentStreak > 0 && settings.LastStreakDate != null && settings.StartStreakDate != null)
            {
                totalTypes = await _userRepository.GetFlameCountsInRangeAsync(
                    targetId, settings.StartStreakDate.Value, settings.LastStreakDate.Value, ct);
            }

            var currentMonth = await _userRepository.GetFlameStatusesByDateRangeAsync(
                targetId, firstDay, lastDay, ct);

            return StreakHelper.BuildProfileResponse(settings, totalTypes, currentMonth, today, includeCalendar);
        }

        public async Task<List<CalendarFlameStatusResponse>> GetProfileCalendarStreakResponse(long userId, DateOnly date, CancellationToken ct)
        {
            var firstDay = new DateOnly(date.Year, date.Month, 1);
            var lastDay = firstDay.AddMonths(1).AddDays(-1);

            var currentMonth = await _userRepository.GetFlameStatusesByDateRangeAsync(
                userId, firstDay, lastDay, ct);

            return StreakHelper.BuildCalendarResponse(currentMonth);
        }

        #endregion
    }
}