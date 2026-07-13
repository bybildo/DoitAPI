using Domain.Enums;

namespace Application.Utils
{
    public static class LearningMemorizationTypeComparer
    {
        public static double CompareStabilityDaysValue(LearningMemorizationType type)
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
    }
}
