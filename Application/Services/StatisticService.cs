using Application.DTOs.Statistics.Requests;
using Application.Interfaces.External;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services
{
    public class StatisticService : IStatisticService
    {
        private ITopicRepository _topicRepository;
        private ITopicFsrsWeightsRepository _topicFsrsWeightsRepository;
        private IReviewLogRepository _reviewLogRepository;
        private ICardStatisticsRepository _cardStatisticsRepository;
        private IUnitOfWork _unitOfWork;
        private IFsrsService _fsrsService;

        public StatisticService(ITopicRepository topicRepository, ITopicFsrsWeightsRepository topicFsrsWeightsRepository, IUnitOfWork unitOfWork,
            IReviewLogRepository reviewLogRepository, ICardStatisticsRepository cardStatisticsRepository, IFsrsService fsrsService)
        {
            _topicRepository = topicRepository;
            _topicFsrsWeightsRepository = topicFsrsWeightsRepository;
            _reviewLogRepository = reviewLogRepository;
            _cardStatisticsRepository = cardStatisticsRepository;
            _unitOfWork = unitOfWork;
            _fsrsService = fsrsService;
        }

        public async Task UpdateStatisticsAsync(Guid userId, UpdateCardStatisticRequest request, CancellationToken ct)
        {
            var parametersTask = _topicFsrsWeightsRepository.GetByCardIdAsync(userId, request.CardId, ct);
            var cardStatisticTask = _cardStatisticsRepository.GetByCardIdAsync(userId, request.CardId, ct);

            await Task.WhenAll(parametersTask, cardStatisticTask);

            var parameters = parametersTask.Result;
            var cardStatistic = cardStatisticTask.Result;

            if (parameters == null)
            {
                var topic = await _topicRepository.GetByCardIdAsync(request.CardId, ct);
                parameters = new TopicFsrsWeights(userId, topic.Id);
                await _topicFsrsWeightsRepository.AddAsync(parameters, ct);
            }

            bool isNewCard = cardStatistic == null;

            if (isNewCard)
                cardStatistic = new CardStatistics(userId, request.CardId);

            Rating rating = CalculateRating(request.TeachingMethod, request.IsCorrect, request.DurationMs, request.MistakesCount);
            cardStatistic.AddAnswer(rating != Rating.Again);

            var updatedCard = _fsrsService.Review(
                cardStatistic.ToFsrsCard(),
                (FSRS.Core.Enums.Rating)rating,
                parameters.FsrsWeight
            );

            int scheduledDays = (updatedCard.Due - DateTime.UtcNow).Days;

            var reviewLog = new ReviewLog(
                cardStatistic,
                rating,
                request.DurationMs,
                scheduledDays
            );

            cardStatistic.UpdateStatistics(updatedCard);

            if (isNewCard)
                await _cardStatisticsRepository.AddAsync(cardStatistic, ct);
            else
                await _cardStatisticsRepository.UpdateAsync(cardStatistic, ct);

            await _reviewLogRepository.AddAsync(reviewLog, ct);

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public Rating CalculateRating(TeachingMethodsType teachingMethod, bool isCorrect, double durationMs, int? mistakesCount)
        {
            if (!isCorrect) return Rating.Again;

            return Rating.Again;
        }
    }
}
