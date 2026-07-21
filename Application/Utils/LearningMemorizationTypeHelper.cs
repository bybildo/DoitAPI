using Domain.Enums;

namespace Application.Utils
{
    public static class LearningMemorizationTypeHelper
    {
        public static double GetTargetStabilityDays(LearningMemorizationType type)
        {
            return type switch
            {
                LearningMemorizationType.Quick => 10.0,
                LearningMemorizationType.Standard => 30.0,
                LearningMemorizationType.Deep => 90.0,
                _ => 30.0
            };
        }

        public static double GetDesiredRetention(LearningMemorizationType type)
        {
            return type switch
            {
                LearningMemorizationType.Quick => 0.95,
                LearningMemorizationType.Standard => 0.9,
                LearningMemorizationType.Deep => 0.85,
                _ => 0.9
            };
        }

        public static int CalculateProgressValue(double stability, CardProgressStatusType status, LearningMemorizationType memorization)
        {
            if (status == CardProgressStatusType.New || stability == 0)
                return 0;

            double targetStabilityDays = LearningMemorizationTypeHelper.GetTargetStabilityDays(memorization);
            double progress = (stability / targetStabilityDays) * 100;

            return Math.Clamp((int)progress, 0, 100);
        }

        public static int CalculateProgressValue(List<double> stabilities, LearningMemorizationType memorization)
        {
            double targetStabilityDays = LearningMemorizationTypeHelper.GetTargetStabilityDays(memorization);

            int sum = 0;

            foreach (var stability in stabilities)
            {
                if (stability == 0)
                    continue;

                double progress = (stability / targetStabilityDays) * 100;
                sum += Math.Clamp((int)progress, 0, 100);
            }

            if (sum == 0) return 0;
            return sum / stabilities.Count;
        }
    }
}
