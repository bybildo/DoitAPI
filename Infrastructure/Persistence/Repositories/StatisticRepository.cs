using Application.DTOs.Statistics.Response;
using Application.Interfaces.Repositories;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class StatisticRepository : IStatisticRepository
    {
        private readonly AppDbContext _dbContext;

        public StatisticRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<StatisticsOverviewResponse> GetOverviewResponseAsync(long userId, CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            var today = DateOnly.FromDateTime(now);
            var tomorrowEnd = now.Date.AddDays(2);
            var nextWeekEnd = now.Date.AddDays(8);
            var nextMonthEnd = now.Date.AddDays(31);

            var createdLessonsCount = await _dbContext.Lessons.AsNoTracking().CountAsync(l => l.UserId == userId && l.CopyFrom == null, ct);

            var viewedLessonsCount = await _dbContext.UserLessonSettings.AsNoTracking().CountAsync(x => x.UserId == userId && x.OpenedAt != null, ct);

            var activityAgg = await _dbContext.UserActivities
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .GroupBy(_ => 1)
                .Select(g => new
                {
                    TotalEnergy = g.Sum(x => x.EnergySpent),
                    ActiveDays = g.Count(x => x.FlameStatus >= FlameStatus.Spark),
                    SparkCount = g.Count(x => x.FlameStatus == FlameStatus.Spark),
                    FlameCount = g.Count(x => x.FlameStatus == FlameStatus.Flame),
                    MaxFlameCount = g.Count(x => x.FlameStatus == FlameStatus.MaxFlame),
                    FrozenCount = g.Count(x => x.FlameStatus == FlameStatus.Frozen)
                })
                .FirstOrDefaultAsync(ct);

            var bestDayRaw = await _dbContext.UserActivities
                .AsNoTracking()
                .Where(x => x.UserId == userId && (x.NewCardsCount + x.ReviewedCardsCount) > 0)
                .OrderByDescending(x => x.NewCardsCount + x.ReviewedCardsCount)
                .ThenByDescending(x => x.EnergySpent)
                .Select(x => new
                {
                    x.Date,
                    CardsCount = x.NewCardsCount + x.ReviewedCardsCount,
                    x.EnergySpent
                })
                .FirstOrDefaultAsync(ct);

            MostActiveDayDto? mostActiveDay = null;
            if (bestDayRaw != null)
            {
                var bestDayStart = bestDayRaw.Date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
                var bestDayEnd = bestDayStart.AddDays(1);

                var bestDayDurationMs = await _dbContext.ReviewLogs
                    .AsNoTracking()
                    .Where(r => r.CardStatistics.UserId == userId
                             && r.ReviewDate >= bestDayStart
                             && r.ReviewDate < bestDayEnd)
                    .SumAsync(r => (double?)r.DurationMs, ct) ?? 0;

                mostActiveDay = new MostActiveDayDto
                {
                    Date = bestDayRaw.Date,
                    CardsCount = bestDayRaw.CardsCount,
                    EnergySpent = Math.Round(bestDayRaw.EnergySpent, 2),
                    StudyTimeSeconds = (int)(bestDayDurationMs / 1000)
                };
            }

            var totalSessions = await _dbContext.UserLessonActivities.AsNoTracking().Where(x => x.UserId == userId).SumAsync(x => (int?)x.SessionCount, ct) ?? 0;

            var cardsAgg = await _dbContext.CardStatistics
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .GroupBy(_ => 1)
                .Select(g => new
                {
                    InteractedCount = g.Count(),
                    LearningCount = g.Count(x => x.Status == CardProgressStatusType.Learning),
                    LearnedCount = g.Count(x => x.Status == CardProgressStatusType.Review && x.Stability >= 21),
                    CorrectAnswers = g.Sum(x => x.CorrectAnswer),
                    IncorrectAnswers = g.Sum(x => x.IncorrectAnswer),
                    TomorrowDue = g.Count(x => x.Due <= tomorrowEnd),
                    NextWeekDue = g.Count(x => x.Due <= nextWeekEnd),
                    NextMonthDue = g.Count(x => x.Due <= nextMonthEnd)
                })
                .FirstOrDefaultAsync(ct);

            var totalCardsInViewedLessons = await _dbContext.Cards
                .AsNoTracking()
                .Where(c => _dbContext.UserLessonSettings.Any(uls => uls.UserId == userId && uls.OpenedAt != null && uls.LessonId == c.LessonId))
                .CountAsync(ct);

            int interacted = cardsAgg?.InteractedCount ?? 0;
            int learned = cardsAgg?.LearnedCount ?? 0;
            int learning = Math.Max(0, interacted - learned);
            int newCards = Math.Max(0, totalCardsInViewedLessons - interacted);

            int totalAnswers = (cardsAgg?.CorrectAnswers ?? 0) + (cardsAgg?.IncorrectAnswers ?? 0);
            double retentionRate = totalAnswers > 0 ? Math.Round((double)cardsAgg!.CorrectAnswers / totalAnswers * 100, 1) : 0;

            var activeDates = await _dbContext.UserActivities
                .AsNoTracking()
                .Where(x => x.UserId == userId && x.FlameStatus != FlameStatus.None)
                .OrderBy(x => x.Date)
                .Select(x => new { x.Date, x.FlameStatus })
                .ToListAsync(ct);

            int longestStreak = 0;
            int currentRun = 0;
            DateOnly? prevDate = null;

            foreach (var item in activeDates)
            {
                if (prevDate.HasValue && item.Date.DayNumber - prevDate.Value.DayNumber > 1)
                {
                    currentRun = 0;
                }

                if (item.FlameStatus >= FlameStatus.Spark)
                {
                    currentRun++;
                    if (currentRun > longestStreak)
                        longestStreak = currentRun;
                }

                prevDate = item.Date;
            }

            var rawWeekdays = await _dbContext.UserActivities
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .GroupBy(x => ((int)x.Date.DayOfWeek + 6) % 7)
                .Select(g => new
                {
                    DayOfWeek = g.Key,
                    CardsCount = g.Sum(x => x.NewCardsCount + x.ReviewedCardsCount),
                    EnergySpent = g.Sum(x => x.EnergySpent)
                })
                .ToListAsync(ct);

            var weekdayMap = rawWeekdays.ToDictionary(x => x.DayOfWeek);
            var weekdayActivity = Enumerable.Range(0, 7)
                .Select(d => new WeekdayActivityDto
                {
                    DayOfWeek = d,
                    CardsCount = weekdayMap.TryGetValue(d, out var w) ? w.CardsCount : 0,
                    EnergySpent = weekdayMap.TryGetValue(d, out var w2) ? Math.Round(w2.EnergySpent, 2) : 0
                })
                .ToList();

            var rawHours = await _dbContext.ReviewLogs
                .AsNoTracking()
                .Where(r => r.CardStatistics.UserId == userId)
                .GroupBy(r => r.ReviewDate.Hour)
                .Select(g => new
                {
                    Hour = g.Key,
                    CardsCount = g.Count()
                })
                .ToListAsync(ct);

            var hourMap = rawHours.ToDictionary(x => x.Hour, x => x.CardsCount);
            var hourlyActivity = Enumerable.Range(0, 24)
                .Select(h => new HourlyActivityDto
                {
                    Hour = h,
                    CardsCount = hourMap.GetValueOrDefault(h, 0)
                })
                .ToList();

            var topLessons = await _dbContext.UserLessonActivities
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .GroupBy(x => new { x.LessonId, x.Lesson!.PublicId, x.Lesson.Title })
                .OrderByDescending(g => g.Sum(x => x.EnergySpent))
                .Take(5)
                .Select(g => new TopLessonStatisticDto
                {
                    LessonPublicId = g.Key.PublicId,
                    Title = g.Key.Title,
                    TotalEnergySpent = Math.Round(g.Sum(x => x.EnergySpent), 2),
                    TotalSessionsCount = g.Sum(x => x.SessionCount)
                })
                .ToListAsync(ct);

            return new StatisticsOverviewResponse
            {
                ViewedLessonsCount = viewedLessonsCount,
                CreatedLessonsCount = createdLessonsCount,
                InteractedCardsCount = interacted,
                LearnedCardsCount = learned,
                TotalFsrsSessionsCount = totalSessions,
                TotalEnergySpent = Math.Round(activityAgg?.TotalEnergy ?? 0, 2),
                LongestStreak = longestStreak,
                ActiveDaysCount = activityAgg?.ActiveDays ?? 0,
                CardsProgress = new CardsProgressDistributionDto
                {
                    NewCount = newCards,
                    LearningCount = learning,
                    LearnedCount = learned
                },
                FutureDue = new FutureDueForecastDto
                {
                    TomorrowCount = cardsAgg?.TomorrowDue ?? 0,
                    NextWeekCount = cardsAgg?.NextWeekDue ?? 0,
                    NextMonthCount = cardsAgg?.NextMonthDue ?? 0
                },
                FlameTotals = new FlameTotalsDto
                {
                    SparkCount = activityAgg?.SparkCount ?? 0,
                    FlameCount = activityAgg?.FlameCount ?? 0,
                    MaxFlameCount = activityAgg?.MaxFlameCount ?? 0,
                    FrozenCount = activityAgg?.FrozenCount ?? 0
                },
                RetentionRate = retentionRate,
                WeekdayActivity = weekdayActivity,
                HourlyActivity = hourlyActivity,
                MostActiveDay = mostActiveDay,
                TopLessons = topLessons
            };
        }

        public async Task<StatisticsActivityResponse> GetActivityResponseAsync(long userId, StatisticsPeriodType period, CancellationToken ct)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            bool isMonthly = period == StatisticsPeriodType.AllTime;

            if (isMonthly)
            {
                return await BuildMonthlyActivityAsync(userId, ct);
            }

            int daysCount = period == StatisticsPeriodType.Week ? 7 : 30;
            var fromDate = today.AddDays(-(daysCount - 1));
            var fromDateTime = fromDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

            var initialGoal = await _dbContext.UserActivities
                .AsNoTracking()
                .Where(x => x.UserId == userId && x.Date < fromDate && x.EnergyGoal != null)
                .OrderByDescending(x => x.Date)
                .Select(x => x.EnergyGoal)
                .FirstOrDefaultAsync(ct)
                ?? await _dbContext.UserSettings
                    .AsNoTracking()
                    .Where(x => x.UserId == userId)
                    .Select(x => (double?)x.DailyEnergy)
                    .FirstOrDefaultAsync(ct) ?? 15;

            var activities = await _dbContext.UserActivities
                .AsNoTracking()
                .Where(x => x.UserId == userId && x.Date >= fromDate && x.Date <= today)
                .ToDictionaryAsync(x => x.Date, ct);

            var reviewStats = await _dbContext.ReviewLogs
                .AsNoTracking()
                .Where(r => r.CardStatistics.UserId == userId && r.ReviewDate >= fromDateTime)
                .GroupBy(r => DateOnly.FromDateTime(r.ReviewDate))
                .Select(g => new
                {
                    Date = g.Key,
                    TotalDurationMs = g.Sum(r => r.DurationMs),
                    TotalAnswers = g.Count(),
                    CorrectAnswers = g.Count(r => r.Rating != Rating.Again)
                })
                .ToDictionaryAsync(x => x.Date, ct);

            var cardsHistory = new List<DailyCardsBarDto>(daysCount);
            var energyHistory = new List<DailyEnergyPointDto>(daysCount);
            var studyTimeHistory = new List<DailyStudyTimePointDto>(daysCount);
            var retentionHistory = new List<DailyRetentionPointDto>(daysCount);

            double currentGoal = initialGoal;

            for (int i = 0; i < daysCount; i++)
            {
                var date = fromDate.AddDays(i);
                activities.TryGetValue(date, out var act);
                reviewStats.TryGetValue(date, out var rev);

                if (act?.EnergyGoal != null)
                {
                    currentGoal = act.EnergyGoal.Value;
                }

                cardsHistory.Add(new DailyCardsBarDto
                {
                    Date = date,
                    NewCardsCount = act?.NewCardsCount ?? 0,
                    ReviewedCardsCount = act?.ReviewedCardsCount ?? 0
                });

                energyHistory.Add(new DailyEnergyPointDto
                {
                    Date = date,
                    EnergySpent = Math.Round(act?.EnergySpent ?? 0, 2),
                    DailyEnergyGoal = currentGoal
                });

                studyTimeHistory.Add(new DailyStudyTimePointDto
                {
                    Date = date,
                    StudyTimeSeconds = rev != null ? (int)(rev.TotalDurationMs / 1000) : 0
                });

                int totalAns = rev?.TotalAnswers ?? 0;
                double retention = totalAns > 0
                    ? Math.Round((double)rev!.CorrectAnswers / totalAns * 100, 1)
                    : 0;

                retentionHistory.Add(new DailyRetentionPointDto
                {
                    Date = date,
                    RetentionRate = retention,
                    TotalAnswersCount = totalAns
                });
            }

            return new StatisticsActivityResponse
            {
                CardsHistory = cardsHistory,
                EnergyHistory = energyHistory,
                StudyTimeHistory = studyTimeHistory,
                RetentionHistory = retentionHistory,
                IsMonthlyGrouped = false
            };
        }

        private async Task<StatisticsActivityResponse> BuildMonthlyActivityAsync(long userId, CancellationToken ct)
        {
            var monthlyActivities = await _dbContext.UserActivities
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .GroupBy(x => new { x.Date.Year, x.Date.Month })
                .OrderBy(g => g.Key.Year)
                .ThenBy(g => g.Key.Month)
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    NewCards = g.Sum(x => x.NewCardsCount),
                    ReviewedCards = g.Sum(x => x.ReviewedCardsCount),
                    EnergySpent = g.Sum(x => x.EnergySpent),
                    LastGoalInMonth = g.Where(x => x.EnergyGoal != null)
                                       .OrderByDescending(x => x.Date)
                                       .Select(x => x.EnergyGoal)
                                       .FirstOrDefault()
                })
                .ToListAsync(ct);

            var monthlyReviews = await _dbContext.ReviewLogs
                .AsNoTracking()
                .Where(r => r.CardStatistics.UserId == userId)
                .GroupBy(r => new { r.ReviewDate.Year, r.ReviewDate.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    TotalDurationMs = g.Sum(r => r.DurationMs),
                    TotalAnswers = g.Count(),
                    CorrectAnswers = g.Count(r => r.Rating != Rating.Again)
                })
                .ToDictionaryAsync(x => (x.Year, x.Month), ct);

            double currentGoal = await _dbContext.UserSettings
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .Select(x => (double?)x.DailyEnergy)
                .FirstOrDefaultAsync(ct) ?? 15;

            var cardsHistory = new List<DailyCardsBarDto>(monthlyActivities.Count);
            var energyHistory = new List<DailyEnergyPointDto>(monthlyActivities.Count);
            var studyTimeHistory = new List<DailyStudyTimePointDto>(monthlyActivities.Count);
            var retentionHistory = new List<DailyRetentionPointDto>(monthlyActivities.Count);

            foreach (var m in monthlyActivities)
            {
                var date = new DateOnly(m.Year, m.Month, 1);
                if (m.LastGoalInMonth.HasValue)
                    currentGoal = m.LastGoalInMonth.Value;

                monthlyReviews.TryGetValue((m.Year, m.Month), out var rev);

                cardsHistory.Add(new DailyCardsBarDto
                {
                    Date = date,
                    NewCardsCount = m.NewCards,
                    ReviewedCardsCount = m.ReviewedCards
                });

                energyHistory.Add(new DailyEnergyPointDto
                {
                    Date = date,
                    EnergySpent = Math.Round(m.EnergySpent, 2),
                    DailyEnergyGoal = currentGoal
                });

                studyTimeHistory.Add(new DailyStudyTimePointDto
                {
                    Date = date,
                    StudyTimeSeconds = rev != null ? (int)(rev.TotalDurationMs / 1000) : 0
                });

                int totalAns = rev?.TotalAnswers ?? 0;
                double retention = totalAns > 0
                    ? Math.Round((double)rev!.CorrectAnswers / totalAns * 100, 1)
                    : 0;

                retentionHistory.Add(new DailyRetentionPointDto
                {
                    Date = date,
                    RetentionRate = retention,
                    TotalAnswersCount = totalAns
                });
            }

            return new StatisticsActivityResponse
            {
                CardsHistory = cardsHistory,
                EnergyHistory = energyHistory,
                StudyTimeHistory = studyTimeHistory,
                RetentionHistory = retentionHistory,
                IsMonthlyGrouped = true
            };
        }
    }
}