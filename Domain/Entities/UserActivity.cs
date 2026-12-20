using Domain.Enums;

namespace Domain.Entities
{
    public class UserActivity
    {
        public long UserId { get; set; }
        public User? User { get; set; }
        public DateOnly Date { get; set; }

        public double EnergySpent { get; set; }
        public double? EnergyGoal { get; set; }
        public int NewCardsCount { get; set; }
        public int ReviewedCardsCount { get; set; }

        public FlameStatus FlameStatus { get; set; } = FlameStatus.None;

        private UserActivity() { }
        public UserActivity(long userId, DateOnly date)
        {
            UserId = userId;
            Date = date;
        }

        public UserActivity(User user, DateOnly date)
        {
            User = user;
            Date = date;
        }
    }
}
