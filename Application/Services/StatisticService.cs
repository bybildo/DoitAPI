using Application.DTOs.Statistics.Requests;
using Application.DTOs.Statistics.Response;
using Application.Interfaces.Events;
using Application.Interfaces.Internal;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Domain.Events;
using Domain.Exceptions;
using System.Text.RegularExpressions;

namespace Application.Services
{
    public class StatisticService : IStatisticService
    {
        private IStatisticRepository _statisticRepository;
        private ITopicRepository _topicRepository;
        private ITopicFsrsWeightsRepository _topicFsrsWeightsRepository;
        private IReviewLogRepository _reviewLogRepository;
        private ICardStatisticsRepository _cardStatisticsRepository;
        private IUnitOfWork _unitOfWork;
        private ICardRepository _cardRepository;
        private IFsrsService _fsrsService;
        private ILessonRepository _lessonRepository;
        private ILessonPrivacyService _privacyService;
        private IDomainEventPublisher _eventPublisher;

        public StatisticService(IStatisticRepository statisticRepository, ITopicRepository topicRepository, ITopicFsrsWeightsRepository topicFsrsWeightsRepository, IUnitOfWork unitOfWork,
            IReviewLogRepository reviewLogRepository, ICardStatisticsRepository cardStatisticsRepository, IFsrsService fsrsService, ICardRepository cardRepository, 
            ILessonRepository lessonRepository, ILessonPrivacyService privacyService, IDomainEventPublisher eventPublisher)
        {
            _statisticRepository = statisticRepository;
            _topicRepository = topicRepository;
            _topicFsrsWeightsRepository = topicFsrsWeightsRepository;
            _reviewLogRepository = reviewLogRepository;
            _cardStatisticsRepository = cardStatisticsRepository;
            _unitOfWork = unitOfWork;
            _cardRepository = cardRepository;
            _fsrsService = fsrsService;
            _lessonRepository = lessonRepository;
            _privacyService = privacyService;
            _eventPublisher = eventPublisher;
        }

        #region Update
        public async Task<(bool isSuccess, double quota, long? lessonId, bool isNewCard)> UpdateStatisticsAsync(long userId, UpdateCardStatisticsRequest request, CancellationToken ct)
        {
            var card = await _cardRepository.GetByIdWithLessonAsync(userId, request.CardId, ct);

            if (card == null)
                throw new EntityNotFoundException(DomainErrors.CardDoesNotExist);

            if (!_privacyService.HasAccess(userId, card.Lesson))
                throw new EntityNotFoundException(DomainErrors.PermisionDenied);

            var parameters = await _topicFsrsWeightsRepository.GetByCardIdAsync(userId, request.CardId, ct);
            var cardStatistic = await _cardStatisticsRepository.GetStatisticForCardAsync(userId, card.Id, card.TermId, card.DefinitionId, ct);
            var prevStatus = cardStatistic?.Status ?? CardProgressStatusType.New;

            bool isNewCard = cardStatistic == null;

            var rating = CalculateRating(
                request.TeachingMethod,
                request.IsCorrect,
                request.DurationMs,
                request.MistakesCount,
                card,
                request.UserAnswer,
                request.CardSide!.Value);

            if (rating == null)
                return (false, 0, null, false);

            if (parameters == null)
            {
                var topic = await _topicRepository.GetByCardIdAsync(request.CardId, ct);
                parameters = new TopicFsrsWeights(userId, topic.Id);
                await _topicFsrsWeightsRepository.AddAsync(parameters, ct);
            }

            var userSettings = card.Lesson.UserLessonSettings.FirstOrDefault();
            if (userSettings == null)
            {
                userSettings = new UserLessonSettings(userId, card.LessonId);
                await _lessonRepository.AddUserLessonSettingsAsync(userSettings, ct);
            }

            if (isNewCard)
            {
                cardStatistic = card.TermId.HasValue && card.DefinitionId.HasValue
                    ? new CardStatistics(userId, card.TermId.Value, card.DefinitionId.Value)
                    : new CardStatistics(userId, card.Id);
            }

            cardStatistic!.AddAnswer(rating != Rating.Again);

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            double desiredRetention = FsrsDeadlineHelper.GetDesiredRetention(userSettings.Deadline, today);
            int? maxInterval = userSettings.Deadline.HasValue
                ? Math.Max(1, userSettings.Deadline.Value.DayNumber - today.DayNumber - 1)
                : null;

            var updatedCard = _fsrsService.Review(
                cardStatistic.ToFsrsCard(),
                (FSRS.Core.Enums.Rating)rating,
                parameters.FsrsWeight,
                desiredRetention,
                maxInterval
            );

            int scheduledDays = (updatedCard.Due - DateTime.UtcNow).Days;

            var reviewLog = new ReviewLog(
                cardStatistic,
                rating.Value,
                request.DurationMs,
                scheduledDays
            );

            int overdueDays = !isNewCard ? Math.Max(0, (DateTime.UtcNow - cardStatistic!.Due).Days) : 0;
            cardStatistic.UpdateStatistics(updatedCard);

            if (isNewCard)
                await _cardStatisticsRepository.AddAsync(cardStatistic, ct);
            else
                await _cardStatisticsRepository.UpdateAsync(cardStatistic, ct);

            await _reviewLogRepository.AddAsync(reviewLog, ct);

            await _eventPublisher.PublishAsync(new CardProcessedEvent(userId, prevStatus, cardStatistic.Status, rating.Value, scheduledDays, request.DurationMs, overdueDays), ct);

            if (prevStatus != CardProgressStatusType.Review && cardStatistic.Status == CardProgressStatusType.Review)
            {
                bool isLessonCompleted = await _cardStatisticsRepository.AreAllCardsInReviewAsync(userId, card.LessonId, excludeCardId: card.Id, ct);

                if (isLessonCompleted) await _eventPublisher.PublishAsync(new LessonCompletedEvent(userId, card.LessonId, userSettings.Deadline), ct);
            }

            await _unitOfWork.SaveChangesAsync(ct);

            double quotaConsumed = isNewCard ? FsrsConstants.NewCoefficient : FsrsConstants.RepeatedCoefficient;
            return (rating != Rating.Again, quotaConsumed, card.LessonId, isNewCard);
        }

        private Rating? CalculateRating(TeachingMethodsType teachingMethod, bool isCorrect, double durationMs, int? mistakesCount, Card expectedCard, string? userAnswer, CardSideType cardSide)
        {
            switch (teachingMethod)
            {
                case TeachingMethodsType.FlashCards:
                    return null;
                case TeachingMethodsType.Choosing:
                    {
                        if (!isCorrect) return Rating.Again;

                        if (mistakesCount is > 0)
                        {
                            return mistakesCount > 1 ? Rating.Again : Rating.Hard;
                        }

                        if (durationMs < 4000) return Rating.Easy;
                        if (durationMs < 10000) return Rating.Good;
                        return Rating.Hard;
                    }
                case TeachingMethodsType.Writing:
                    {
                        if (userAnswer == null) return null;
                        var targetCollocation = cardSide == CardSideType.Term ? expectedCard.Definition : expectedCard.Term;
                        bool isSentence = targetCollocation != null && StringUtils.IsSentence(targetCollocation.WordsCount);

                        (isCorrect, bool isTypo) = isTypingPermissible(expectedCard, userAnswer, cardSide);

                        if (isSentence && !isCorrect) return null;
                        if (!isCorrect) return Rating.Again;

                        double baseReactionTimeMs = 2000;
                        double timePerCharacterMs = 500;

                        string rawExpectedText = cardSide == CardSideType.Term ? expectedCard.Definition?.Text : expectedCard.Term?.Text;
                        string expectedText = StripMarkdown(rawExpectedText ?? string.Empty);
                        int lengthForCalculation = expectedText.Length;

                        double easyThresholdMs = baseReactionTimeMs + (lengthForCalculation * timePerCharacterMs);
                        double goodThresholdMs = easyThresholdMs * 1.5;

                        if (durationMs < easyThresholdMs)
                            return isTypo ? Rating.Good : Rating.Easy;
                        if (durationMs < goodThresholdMs)
                            return isTypo ? Rating.Hard : Rating.Good;

                        return Rating.Hard;
                    }
                case TeachingMethodsType.AuditionWriting:
                    {
                        if (userAnswer == null) return null;
                        (isCorrect, bool isTypo) = isTypingPermissible(expectedCard, userAnswer, cardSide);

                        var targetCollocation = cardSide == CardSideType.Term ? expectedCard.Definition : expectedCard.Term;
                        bool isSentence = targetCollocation != null && StringUtils.IsSentence(targetCollocation.WordsCount);

                        if (isSentence && !isCorrect) return null;
                        if (!isCorrect) return Rating.Again;

                        string expectedText = cardSide == CardSideType.Term ? expectedCard.Definition?.Text : expectedCard.Term?.Text;
                        int lengthForCalculation = expectedText != null ? expectedText.Length : 0;

                        double baseReactionTimeMs = 2000;
                        double timePerCharacterMs = 500;

                        double estimatedAudioDurationMs = 1000 + (lengthForCalculation * 120);

                        double easyThresholdMs = baseReactionTimeMs + estimatedAudioDurationMs + (lengthForCalculation * timePerCharacterMs);
                        double goodThresholdMs = easyThresholdMs * 1.5;

                        if (durationMs < easyThresholdMs)
                            return isTypo ? Rating.Good : Rating.Easy;
                        if (durationMs < goodThresholdMs)
                            return isTypo ? Rating.Hard : Rating.Good;

                        return Rating.Hard;
                    }
                case TeachingMethodsType.AuditionChoosing:
                    {
                        if (!isCorrect) return Rating.Again;

                        if (mistakesCount is > 0)
                        {
                            return mistakesCount > 1 ? Rating.Again : Rating.Hard;
                        }

                        string promptText = cardSide == CardSideType.Term ? expectedCard.Term?.Text : expectedCard.Definition?.Text;
                        int lengthForCalculation = promptText != null ? promptText.Length : 0;

                        double estimatedAudioDurationMs = 1000 + (lengthForCalculation * 120);

                        double easyThresholdMs = 4000 + estimatedAudioDurationMs;
                        double goodThresholdMs = 10000 + estimatedAudioDurationMs;

                        if (durationMs < easyThresholdMs) return Rating.Easy;
                        if (durationMs < goodThresholdMs) return Rating.Good;

                        return Rating.Hard;
                    }
                case TeachingMethodsType.Matching:
                    {
                        if (!isCorrect) return Rating.Again;

                        if (mistakesCount > 0)
                        {
                            return mistakesCount > 1 ? Rating.Again : Rating.Hard;
                        }

                        if (durationMs < 5000) return Rating.Easy;

                        if (durationMs < 12000) return Rating.Good;

                        return Rating.Hard;
                    }
                case TeachingMethodsType.TrueOrFalse:
                    {
                        if (!isCorrect) return Rating.Again;

                        if (mistakesCount > 0) return Rating.Again;

                        if (durationMs < 3000) return Rating.Easy;
                        if (durationMs < 8000) return Rating.Good;

                        return Rating.Hard;
                    }
                case TeachingMethodsType.RestoreOrder:
                    {
                        if (!isCorrect) return Rating.Again;

                        if (mistakesCount > 0)
                        {
                            return mistakesCount > 1 ? Rating.Again : Rating.Hard;
                        }

                        var targetCollocation = cardSide == CardSideType.Term ? expectedCard.Definition : expectedCard.Term;
                        int wordsCount = targetCollocation?.WordsCount ?? 0;

                        if (wordsCount < 4) wordsCount = 4;

                        double baseReactionTimeMs = 2500;
                        double timePerWordMs = 1600;

                        double easyThresholdMs = baseReactionTimeMs + (wordsCount * timePerWordMs);
                        double goodThresholdMs = easyThresholdMs * 1.5;

                        if (durationMs < easyThresholdMs) return Rating.Easy;
                        if (durationMs < goodThresholdMs) return Rating.Good;

                        return Rating.Hard;
                    }
                case TeachingMethodsType.CompleteSentence:
                    {
                        if (!isCorrect) return Rating.Again;

                        if (mistakesCount > 0)
                        {
                            return mistakesCount > 1 ? Rating.Again : Rating.Hard;
                        }

                        var targetCollocation = cardSide == CardSideType.Term ? expectedCard.Definition : expectedCard.Term;
                        int wordsCount = targetCollocation?.WordsCount ?? 0;

                        if (wordsCount < 4) wordsCount = 4;

                        int blanksCount = string.IsNullOrEmpty(userAnswer) ? 1 : userAnswer.Split(',').Length;

                        double baseReactionTimeMs = 2000;

                        double readingTimeMs = wordsCount * 300;

                        double interactionTimeMs = blanksCount * 2500;

                        double easyThresholdMs = baseReactionTimeMs + readingTimeMs + interactionTimeMs;
                        double goodThresholdMs = easyThresholdMs * 1.5;

                        if (durationMs < easyThresholdMs) return Rating.Easy;
                        if (durationMs < goodThresholdMs) return Rating.Good;

                        return Rating.Hard;
                    }
                default:
                    return null;
            }
        }

        private (bool isCorrect, bool isTypo) isTypingPermissible(Card card, string userAnswer, CardSideType side)
        {
            string? rawExpectedAnswer = side == CardSideType.Term
                ? card.Definition?.Text
                : card.Term?.Text;

            string expectedAnswer = StripMarkdown(rawExpectedAnswer ?? string.Empty);

            if (string.IsNullOrWhiteSpace(expectedAnswer))
                return (isCorrect: false, isTypo: false);

            int typoDistance = StringUtils.GetLevenshteinDistance(expectedAnswer.ToLower(), userAnswer.Trim().ToLower());

            int allowedTypos = expectedAnswer.Length > 6 ? 2 : 1;

            if (typoDistance == 0)
                return (isCorrect: true, isTypo: false);

            if (typoDistance <= allowedTypos)
                return (isCorrect: true, isTypo: true);

            return (isCorrect: false, isTypo: false);
        }

        private static string StripMarkdown(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return text;

            text = Regex.Replace(text, @"```[\s\S]*?```", m => m.Value.Replace("```", "").Trim());
            text = Regex.Replace(text, @"`([^`]+)`", "$1");
            text = Regex.Replace(text, @"\$\$?([^$]+)\$\$?", "$1");
            text = Regex.Replace(text, @"(\*\*|__|\*|_|~~)", "");
            return text.Trim();
        }
        #endregion

        #region Get
        public async Task<StatisticsOverviewResponse> GetOverviewResponseAsync(long userId, CancellationToken ct)
        {
           return await _statisticRepository.GetOverviewResponseAsync(userId, ct);
        }

        public async Task<StatisticsActivityResponse> GetActivityResponseAsync(long userId, StatisticsPeriodType period, CancellationToken ct)
        {
            return await _statisticRepository.GetActivityResponseAsync(userId, period, ct);
        }
        #endregion
    }
}
