using FSRS.Core.Enums;
using FSRS.Core.Models;

public interface IFsrsService
{
    Card Review(Card card, Rating rating, double[] parameters, double desiredRetention = 0.9, int? maximumInterval = null);
}