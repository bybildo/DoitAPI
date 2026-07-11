using FSRS.Core.Enums;
using FSRS.Core.Models;
using FSRS.Core.Services;

public class FsrsService : IFsrsService
{
    public Card Review(Card card, Rating rating, double[] parameters, double desiredRetention = 0.9)
    {
        var scheduler = new Scheduler(
            desiredRetention: desiredRetention,
            parameters: parameters
        );

        var (updatedCard, _) = scheduler.ReviewCard(card, rating);

        return updatedCard;
    }
}