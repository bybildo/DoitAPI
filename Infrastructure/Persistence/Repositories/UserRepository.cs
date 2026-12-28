using Application.DTOs.Search.Requests;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _dbContext;

        public UserRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<User?> GetByIdAsync(long id, CancellationToken ct)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<long?> GetIdByPublicIdAsync(Guid id, CancellationToken ct)
        {
            return await _dbContext.Users.Where(x => x.PublicId == id).Select(x => (long?)x.Id).FirstOrDefaultAsync(ct);
        }

        public async Task<(User? User, int UnreadCount)> GetByIdWithSettingsAndActivityAndMessageCountAsync(long id, DateOnly today, CancellationToken ct)
        {
            var yesterday = today.AddDays(-1);

            var result = await _dbContext.Users
                .Include(x => x.UserSettings)
                .Include(x => x.UserActivities.Where(a => a.Date == today || a.Date == yesterday))
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    User = x,
                    UnreadCount = _dbContext.Notifications.Count(n =>
                        (n.UserId == id && !n.IsRead) ||
                        (n.UserId == null && !n.GlobalReads.Any(r => r.UserId == id && (r.IsRead || r.IsDeleted))))
                })
                .FirstOrDefaultAsync(ct);

            return result is null ? (null, 0) : (result.User, result.UnreadCount);
        }

        public async Task<User?> GetByPublicIdAsync(Guid publicUserId, CancellationToken ct)
        {
            return await _dbContext.Users.Where(x => x.PublicId == publicUserId).FirstOrDefaultAsync(ct);
        }

        public async Task<List<long>> GetIdsByPublicIdsAsync(List<Guid> publicIds, CancellationToken ct)
        {
            return await _dbContext.Users.Where(x => publicIds.Contains(x.PublicId)).Select(x => x.Id).ToListAsync(ct);
        }

        public async Task<List<User>> GetByIdsAsync(List<long> ids, CancellationToken ct)
        {
            return await _dbContext.Users.Where(x => ids.Contains(x.Id)).ToListAsync(ct);
        }

        public async Task<List<User>> GetBySearchRequestAsync(long userId, SearchRequest request, CancellationToken ct)
        {
            string searchText = request.Text.Trim();

            var query = _dbContext.Users
                .Where(x => EF.Functions.ILike(x.Name, $"{searchText}%") || EF.Functions.ILike(x.Username, $"{searchText}%"));

            if (request.InteractedOnly)
            {
                query = query.Where(x => x.Lessons.Any(l => l.UserLessonSettings.Any(s => s.UserId == userId)));
            }

            query = query
                .OrderBy(x =>
                    EF.Functions.ILike(x.Username, searchText) ? 0 :
                    EF.Functions.ILike(x.Username, $"{searchText}%") ? 1 :
                    EF.Functions.ILike(x.Name, searchText) ? 2 :
                    EF.Functions.ILike(x.Name, $"{searchText}%") ? 3 : 4
                );

            if (request.Skip > 0)
                query = query.Skip(request.Skip);
                
            if (request.Take > 0)
                query = query.Take(request.Take);

            return await query.ToListAsync(ct);
        }

        public async Task<bool> IsUsernameTakenAsync(string username, CancellationToken ct)
        {
            return await _dbContext.Users.AnyAsync(x => EF.Functions.ILike(x.Username, username), ct);
        }

        public async Task<List<long>> GetIdsByUsernamesAsync(List<string> usernames, CancellationToken ct)
        {
            return await _dbContext.Users.Where(x => usernames.Contains(x.Username)).Select(x => x.Id).ToListAsync(ct);
        }

        public async Task<int?> GetFirstAvailableUsernameSuffixAsync(string baseName, CancellationToken ct)
        {
            var usernames = await _dbContext.Users
                .Where(u => u.Username.StartsWith(baseName))
                .Select(u => u.Username)
                .ToListAsync(ct);

            if (usernames.Count == 0)
                return null;

            var usedSuffixes = new HashSet<int>();

            foreach (var username in usernames)
            {
                if (username.Length <= baseName.Length)
                    continue;

                if (int.TryParse(username.AsSpan(baseName.Length), out var suffix))
                    usedSuffixes.Add(suffix);
            }

            var firstAvailable = 0;

            while (usedSuffixes.Contains(firstAvailable))
                firstAvailable++;

            return firstAvailable;
        }

        public async Task<UserSettings?> GetUserSettingsAsync(long userId, CancellationToken ct)
        {
            return await _dbContext.UserSettings.FirstOrDefaultAsync(x => x.UserId == userId, ct);
        }

        public async Task<(UserSettings? Settings, UserActivity? Activity)> GetUserSettingsAndDailyActivityAsync(long userId, DateOnly date, CancellationToken ct)
        {
            var data = await _dbContext.Users
                .Where(u => u.Id == userId)
                .Select(u => new
                {
                    u.UserSettings,
                    DailyActivity = u.UserActivities.FirstOrDefault(a => a.Date == date)
                })
                .FirstOrDefaultAsync(ct);

            return (data?.UserSettings, data?.DailyActivity);
        }

        public async Task AddUserSettingsAsync(UserSettings userSettings, CancellationToken ct)
        {
            await _dbContext.UserSettings.AddAsync(userSettings, ct);
        }

        public Task AddUserActivityAsync(UserActivity activity, CancellationToken ct)
        {
            _dbContext.Add(activity);
            return Task.CompletedTask;
        }

        public Task AddUserActivitiesAsync(List<UserActivity> activities, CancellationToken ct)
        {
            _dbContext.UserActivities.AddRange(activities);
            return Task.CompletedTask;
        }

        public async Task<(UserSettings? Settings, List<UserActivity> Activities)> GetSettingsAndActivitiesRangeAsync(long userId, DateOnly from, DateOnly to, CancellationToken ct)
        {
            var settings = await _dbContext.UserSettings.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, ct);
            var activities = await _dbContext.UserActivities.AsNoTracking().Where(x => x.UserId == userId && x.Date >= from && x.Date <= to).ToListAsync(ct);

            return (settings, activities);
        }

        public async Task<Dictionary<FlameStatus, int>> GetFlameCountsInRangeAsync(long userId, DateOnly from, DateOnly to, CancellationToken ct)
        {
            return await _dbContext.UserActivities
                .AsNoTracking()
                .Where(x => x.UserId == userId && x.Date >= from && x.Date <= to)
                .GroupBy(x => x.FlameStatus)
                .ToDictionaryAsync(g => g.Key, g => g.Count(), ct);
        }

        public async Task<Dictionary<DateOnly, FlameStatus>> GetFlameStatusesByDateRangeAsync(long userId, DateOnly from, DateOnly to, CancellationToken ct)
        {
            return await _dbContext.UserActivities
                .AsNoTracking()
                .Where(x => x.UserId == userId && x.Date >= from && x.Date <= to)
                .ToDictionaryAsync(x => x.Date, x => x.FlameStatus, ct);
        }

        public async Task<int> GetConsecutiveMaxFlameDaysBeforeTodayAsync(long userId, DateOnly today, CancellationToken ct)
        {
            var yesterday = today.AddDays(-1);
            var minDate = today.AddDays(-366);

            var recentActivities = await _dbContext.UserActivities
                .Where(a => a.UserId == userId && a.Date >= minDate && a.Date <= yesterday)
                .OrderByDescending(a => a.Date)
                .Select(a => new { a.Date, a.FlameStatus })
                .ToListAsync(ct);

            int streak = 0;
            var expectedDate = yesterday;

            foreach (var activity in recentActivities)
            {
                if (activity.Date != expectedDate)
                    break; 

                if (activity.FlameStatus == FlameStatus.MaxFlame)
                {
                    streak++;
                    expectedDate = expectedDate.AddDays(-1);
                }
                else if (activity.FlameStatus == FlameStatus.Frozen)
                    expectedDate = expectedDate.AddDays(-1);
                else
                    break;
            }

            return streak;
        }
    }
}
