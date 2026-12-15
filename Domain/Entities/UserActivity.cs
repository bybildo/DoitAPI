namespace Domain.Entities
{
    public class UserActivity
    {
        public long UserId { get; set; }
        public User? User { get; set; }
        public DateOnly Date { get; set; }
        public double EnergySpent { get; set; }
        public int NewCardsCount { get; set; }
        public int ReviewedCardsCount { get; set; }
    }
}
