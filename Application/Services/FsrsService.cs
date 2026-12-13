using FSRS.Core.Enums;
using FSRS.Core.Models;
using FSRS.Core.Services;

public class FsrsService : IFsrsService
{
    public Card Review(Card card, Rating rating, double[] parameters, double desiredRetention = 0.9, int? maximumInterval = null)
    {
        var scheduler = new Scheduler(
            desiredRetention: desiredRetention,
            parameters: parameters,
            maximumInterval: maximumInterval ?? 36500
        );

        var (updatedCard, _) = scheduler.ReviewCard(card, rating);

        return updatedCard;
    }
}