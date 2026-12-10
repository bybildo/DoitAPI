using Application.DTOs.Cards.Responses;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;

namespace Application.Utils
{
    public static class TeachingMethodUtils
    {
        public static List<TeachingMethodsType> GetAvailableTeachingMethods(Lesson lesson)
        {
            bool isLanguage = lesson.TopicId == SystemTopicIds.Language;

            return BuildAvailableTeachingMethods(
                hasSentences: lesson.HasSentences,
                hasWords: !lesson.HasSentences,
                hasLanguageAudio: isLanguage,
                hasLanguageWordsAudio: isLanguage && !lesson.HasSentences
            );
        }

        public static List<TeachingMethodsType> GetAvailableTeachingMethods(int totalCardsCount, bool hasSentences, bool hasWords, bool hasLanguageAudio, bool hasLanguageWordsAudio)
        {
            if (totalCardsCount == 0)
                return [];

            return BuildAvailableTeachingMethods(hasSentences, hasWords, hasLanguageAudio, hasLanguageWordsAudio);
        }

        private static List<TeachingMethodsType> BuildAvailableTeachingMethods(bool hasSentences, bool hasWords, bool hasLanguageAudio, bool hasLanguageWordsAudio)
        {
            var methods = new List<TeachingMethodsType>
            {
                TeachingMethodsType.FSRS,
                TeachingMethodsType.FlashCards,
                TeachingMethodsType.Choosing
            };

            if (hasSentences)
            {
                methods.Add(TeachingMethodsType.RestoreOrder);
                methods.Add(TeachingMethodsType.CompleteSentence);
            }

            if (hasWords)
                methods.Add(TeachingMethodsType.Writing);

            if (hasLanguageAudio)
                methods.Add(TeachingMethodsType.AuditionChoosing);

            if (hasLanguageWordsAudio)
                methods.Add(TeachingMethodsType.AuditionWriting);

            methods.Add(TeachingMethodsType.Matching);
            methods.Add(TeachingMethodsType.TrueOrFalse);
            methods.Add(TeachingMethodsType.Memory);

            return methods;
        }

        public static Dictionary<CardWithProgressResponse, TeachingMethodsType> CalculateTeachingMethods(List<CardWithProgressResponse> cards)
        {
            var result = new Dictionary<CardWithProgressResponse, TeachingMethodsType>();

            var cardsByDifficulty = new Dictionary<DifficultyLevel, List<CardWithProgressResponse>>
            {
                { DifficultyLevel.Easy, new List<CardWithProgressResponse>() },
                { DifficultyLevel.Medium, new List<CardWithProgressResponse>() },
                { DifficultyLevel.Hard, new List<CardWithProgressResponse>() }
            };

            foreach (var card in cards)
            {
                var difficulty = CalculateCardDifficulty(card.Progress);
                cardsByDifficulty[difficulty].Add(card);
            }

            var basicDifficulties = new[] { DifficultyLevel.Easy, DifficultyLevel.Hard };
            foreach (var diff in basicDifficulties)
            {
                foreach (var card in cardsByDifficulty[diff])
                {
                    var pickedMethod = diff.GetRandomMethod();
                    result[card] = AdjustMethodForCardContent(card, pickedMethod);
                }
            }

            var mediumCards = cardsByDifficulty[DifficultyLevel.Medium];
            int mIndex = 0;

            while (mIndex < mediumCards.Count)
            {
                int cardsLeft = mediumCards.Count - mIndex;

                if (cardsLeft >= 3)
                {
                    int chunkSize = (cardsLeft == 3 || cardsLeft == 5) ? cardsLeft : 4;
                    var chunk = mediumCards.Skip(mIndex).Take(chunkSize).ToList();

                    var methodForChunk = DifficultyLevel.Medium.GetRandomMethod();

                    foreach (var card in chunk)
                    {
                        var method = methodForChunk == TeachingMethodsType.Matching
                            ? TeachingMethodsType.Matching
                            : TeachingMethodsType.AuditionChoosing;

                        result[card] = AdjustMethodForCardContent(card, method);
                    }
                    mIndex += chunkSize;
                }
                else
                {
                    var card = mediumCards[mIndex];
                    result[card] = AdjustMethodForCardContent(card, TeachingMethodsType.AuditionChoosing);
                    mIndex++;
                }
            }

            return result;
        }

        private static TeachingMethodsType AdjustMethodForCardContent(CardWithProgressResponse card, TeachingMethodsType method)
        {
            bool isSentence = StringUtils.IsSentence(card.Card.TermWordCount) || StringUtils.IsSentence(card.Card.DefinitionWordCount);

            if (!isSentence)
                return method;

            if (method == TeachingMethodsType.Writing || method == TeachingMethodsType.AuditionWriting)
            {
                return Random.Shared.Next(2) == 0
                    ? TeachingMethodsType.RestoreOrder
                    : TeachingMethodsType.CompleteSentence;
            }

            if (method == TeachingMethodsType.Matching)
            {
                return TeachingMethodsType.Choosing;
            }

            return method;
        }

        private static DifficultyLevel CalculateCardDifficulty(CardProgressResponse progress)
        {
            if (progress.Status == CardProgressStatusType.New || progress.Status == CardProgressStatusType.Relearning)
                return DifficultyLevel.Easy;

            if (progress.Status == CardProgressStatusType.Learning || progress.Stability <= 3.0)
                return DifficultyLevel.Easy;

            if (progress.Stability > 3.0 && progress.Stability <= 7.0)
                return DifficultyLevel.Medium;

            return DifficultyLevel.Hard;
        }

        public static DifficultyLevel GetDifficulty(this TeachingMethodsType methodType)
        {
            return MethodToDifficulty.TryGetValue(methodType, out var difficulty) ? difficulty : DifficultyLevel.None;
        }

        public static TeachingMethodsType GetRandomMethod(this DifficultyLevel difficulty)
        {
            if (DifficultyToMethods.TryGetValue(difficulty, out var availableMethods))
            {
                return availableMethods[Random.Shared.Next(availableMethods.Length)];
            }

            return TeachingMethodsType.FlashCards;
        }

        private static readonly Dictionary<TeachingMethodsType, DifficultyLevel> MethodToDifficulty = new()
        {
            { TeachingMethodsType.FlashCards, DifficultyLevel.None },
            { TeachingMethodsType.Memory, DifficultyLevel.None },

            { TeachingMethodsType.TrueOrFalse, DifficultyLevel.Easy },
            { TeachingMethodsType.Choosing, DifficultyLevel.Easy },

            { TeachingMethodsType.Matching, DifficultyLevel.Medium },
            { TeachingMethodsType.AuditionChoosing, DifficultyLevel.Medium },

            { TeachingMethodsType.Writing, DifficultyLevel.Hard },
            { TeachingMethodsType.AuditionWriting, DifficultyLevel.Hard }
        };

        private static readonly Dictionary<DifficultyLevel, TeachingMethodsType[]> DifficultyToMethods =
            MethodToDifficulty.GroupBy(kvp => kvp.Value).ToDictionary(g => g.Key, g => g.Select(kvp => kvp.Key).ToArray());
    }
}
