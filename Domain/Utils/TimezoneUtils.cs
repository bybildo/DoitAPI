namespace Application.Utils
{
    public interface IUserTimezoneContext
    {
        string? TimezoneId { get; set; }
    }

    public class UserTimezoneContext : IUserTimezoneContext
    {
        public string? TimezoneId { get; set; }
    }

    public static class TimezoneUtils
    {
        public static DateTime GetUserLocalTime(string? timezoneId)
        {
            if (string.IsNullOrWhiteSpace(timezoneId))
                return DateTime.UtcNow;

            try
            {
                var timeZone = TimeZoneInfo.FindSystemTimeZoneById(timezoneId.Trim());
                return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);
            }
            catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException)
            {
                return DateTime.UtcNow;
            }
        }

        public static DateTime GetNextMidnightUtc(DateTime utcNow, string? timezoneId)
        {
            if (string.IsNullOrWhiteSpace(timezoneId))
                return utcNow.Date.AddDays(1);

            try
            {
                var timeZone = TimeZoneInfo.FindSystemTimeZoneById(timezoneId.Trim());
                var localNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utcNow, DateTimeKind.Utc), timeZone);
                var nextLocalMidnight = localNow.Date.AddDays(1);

                if (timeZone.IsInvalidTime(nextLocalMidnight))
                    nextLocalMidnight = nextLocalMidnight.AddHours(1);

                return TimeZoneInfo.ConvertTimeToUtc(nextLocalMidnight, timeZone);
            }
            catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException)
            {
                return utcNow.Date.AddDays(1);
            }
        }
        public static DateOnly GetUserLocalDate(DateTime utcDateTime, string? timezoneId)
        {
            if (string.IsNullOrWhiteSpace(timezoneId))
                return DateOnly.FromDateTime(utcDateTime);

            try
            {
                var timeZone = TimeZoneInfo.FindSystemTimeZoneById(timezoneId.Trim());
                var localTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc), timeZone);
                return DateOnly.FromDateTime(localTime);
            }
            catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException)
            {
                return DateOnly.FromDateTime(utcDateTime);
            }
        }

        public static DateOnly GetUserLocalDate(string? timezoneId) => DateOnly.FromDateTime(GetUserLocalTime(timezoneId));
    }
}
