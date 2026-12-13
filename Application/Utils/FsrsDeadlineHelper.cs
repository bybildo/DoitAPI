using Domain.Enums;

namespace Application.Utils
{
    public static class FsrsDeadlineHelper
    {
        private const double DefaultDesiredRetention = 0.90;
        private const double MinTargetStabilityDays = 3.0;

        public static double GetDesiredRetention(DateOnly? deadline, DateOnly? today = null)
        {
            if (!deadline.HasValue)
                return DefaultDesiredRetention;

            var currentDate = today ?? DateOnly.FromDateTime(DateTime.UtcNow);
            int daysRemaining = deadline.Value.DayNumber - currentDate.DayNumber;

            return daysRemaining switch
            {
                <= 14 => 0.95,
                <= 30 => 0.92,
                _ => 0.90
            };
        }

        public static int? CalculateProgressValue(double stability, DateOnly? deadline, DateOnly? today = null)
        {
            if (!deadline.HasValue)
                return null;

            if (stability <= 0)
                return 0;

            double targetStabilityDays = GetTargetStabilityDays(deadline.Value, today);
            double progress = (stability / targetStabilityDays) * 100.0;

            return Math.Clamp((int)progress, 0, 100);
        }

        public static int? CalculateProgressValue(IReadOnlyCollection<double> stabilities, DateOnly? deadline, DateOnly? today = null)
        {
            if (!deadline.HasValue)
                return null;

            if (stabilities.Count == 0)
                return 0;

            double targetStabilityDays = GetTargetStabilityDays(deadline.Value, today);
            int sum = 0;

            foreach (var stability in stabilities)
            {
                if (stability <= 0)
                    continue;

                double progress = (stability / targetStabilityDays) * 100.0;
                sum += Math.Clamp((int)progress, 0, 100);
            }

            return sum / stabilities.Count;
        }

        private static double GetTargetStabilityDays(DateOnly deadline, DateOnly? today = null)
        {
            var currentDate = today ?? DateOnly.FromDateTime(DateTime.UtcNow);
            int daysRemaining = deadline.DayNumber - currentDate.DayNumber;

            return Math.Max(MinTargetStabilityDays, daysRemaining);
        }
    }
}
