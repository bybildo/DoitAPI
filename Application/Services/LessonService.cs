using Application.DTOs.Cards.Request;
using Application.DTOs.Cards.Responses;
using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
using Application.DTOs.Search.Requests;
using Application.Interfaces.External;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.ValueObjects;
using Infrastructure.Persistence.Repositories;

namespace Application.Services
{
    public class LessonService : ILessonService
    {
        ILessonRepository _lessonRepository;
        ICollocationService _collocationService;
        ITopicService _topicService;
        ICardStatisticsRepository _cardStatisticsRepository;
        ICardRepository _cardRepository;
        IUserAuthRepository _userAuthRepository;
        IUserRepository _userRepository;
        IUnitOfWork _unitOfWork;
        ITagRepository _tagRepository;
        ILessonDraftRepository _lessonDraftRepository;
        IFileStorageService _fileStorageService;
        IAudioService _audioService;

        public LessonService(ILessonRepository lessonRepository, ICollocationService collocationService, ITopicService topicService, IUserAuthRepository userAuthRepository,
            ICardStatisticsRepository cardStatisticsRepository, IUnitOfWork unitOfWork, ITagRepository tagRepository, ILessonDraftRepository lessonDraftRepository,
            IFileStorageService fileStorageService, IAudioService audioService, ICardRepository cardRepository, IUserRepository userRepository)
        {
            _lessonRepository = lessonRepository;
            _collocationService = collocationService;
            _topicService = topicService;
            _userAuthRepository = userAuthRepository;
            _unitOfWork = unitOfWork;
            _cardStatisticsRepository = cardStatisticsRepository;
            _tagRepository = tagRepository;
            _lessonDraftRepository = lessonDraftRepository;
            _fileStorageService = fileStorageService;
            _audioService = audioService;
            _cardRepository = cardRepository;
            _userRepository = userRepository;
        }

        #region Lessons
        public async Task<Guid> AddAsync(long userId, AddLessonRequest lessonRequest, CancellationToken ct)
        {
            if (lessonRequest.FromDraftId != null)
                await DeleteDraftAsync(userId, lessonRequest.FromDraftId.Value, ct);

            var lastLesson = (await _lessonRepository.GetListByUserIdAsync(userId, 1, ct)).FirstOrDefault();
            if (lastLesson != null &&
                lastLesson.Title == lessonRequest.Title &&
                DateTime.UtcNow - lastLesson.CreatedAt < TimeSpan.FromMinutes(1))
            {
                throw new EntityAlreadyExistsException(DomainErrors.DuplicatedLesson);
            }

            var topic = await _topicService.GetTopicByNameAsync(lessonRequest.Topic, ct);
            if (topic == null)
                throw new EntityCreationException(DomainErrors.TopicDoesNotExist);

            var allUniqueTexts = lessonRequest.Cards
                .SelectMany(x => new[] { x.Term, x.Definition })
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();

            Dictionary<string, Collocation> collocationMap;
            if (topic.Id == SystemTopicIds.Language)
                collocationMap = await _collocationService.GetOrCreateMapWithAudioAsync(allUniqueTexts, AzureSpeechUtils.GetVoiceDetails(lessonRequest.FromLanguage).LanguageCode,
                    AzureSpeechUtils.GetVoiceDetails(lessonRequest.ToLanguage).LanguageCode, ct);
            else
                collocationMap = await _collocationService.GetOrCreateMapAsync(allUniqueTexts, ct);

            if (collocationMap.Values.Any(c => c.Id == 0))
            {
                await _unitOfWork.SaveChangesAsync(ct);
            }

            var normalizedTags = lessonRequest.Tags.Select(x => StringUtils.GetNormilizedTag(x)).Where(x => x.Length >= LessonConstants.MinTagTextLength && x.Length <= LessonConstants.MaxTagTextLength).ToList();
            var tags = await _tagRepository.GetOrCreateIdsAsync(normalizedTags, ct);

            topic.AddUses();
            collocationMap.Values.ToList().ForEach(x => x.AddUses());
            tags.ToList().ForEach(x => x.AddUses());

            Guid lessonId = Guid.NewGuid();

            var cards = lessonRequest.Cards.Select((c, i) =>
            {
                var term = !string.IsNullOrWhiteSpace(c.Term) ? collocationMap[c.Term] : null;
                var def = !string.IsNullOrWhiteSpace(c.Definition) ? collocationMap[c.Definition] : null;

                var card = new Card(term?.Id, def?.Id, c.TermImageUrl, c.DefinitionImageUrl)
                {
                    Term = term,
                    Definition = def,
                    Index = i
                };

                return card;
            }).ToList();

            bool isLessonHasSentences = CheckIfLessonHasSentences(cards);
            bool isHasImage = cards.Any(c => !string.IsNullOrWhiteSpace(c.TermImageUrl) || !string.IsNullOrWhiteSpace(c.DefinitionImageUrl));

            var lessonTags = tags.Select(t => new LessonTag(t)).ToList();

            var lesson = new Lesson(
                lessonId,
                userId,
                lessonRequest.Title,
                lessonRequest.Description,
                topic.Id,
                cards,
                lessonRequest.FromLanguage,
                lessonRequest.ToLanguage,
                lessonTags
            )
            {
                Privacy = lessonRequest.Privacy,
                ImageUrl = lessonRequest.ImageUrl ?? string.Empty,
                IsHavePictures = isHasImage,
                HasSentences = isLessonHasSentences
            };

            cards.ForEach(c => c.Lesson = lesson);
            lessonTags.ForEach(t => t.Lesson = lesson);

            if (topic.Id == SystemTopicIds.Language)
                await _audioService.UploadAudioToLessonCards(lesson, ct);

            await _lessonRepository.AddAsync(lesson, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return lesson.PublicId;
        }

        public async Task<LessonResponse> GetLessonByIdAsync(long userId, Guid lessonId, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicIdAsyncWithDetails(userId, lessonId, ct);

            if (lesson == null || (lesson.Privacy == PrivacyType.Private && lesson.UserId != userId))
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var userLessonSettings = lesson.UserLessonSettings.FirstOrDefault();
            var openedAt = userLessonSettings?.OpenedAt ?? null;
            var isFavorite = userLessonSettings?.IsFavorite ?? false;

            var memorizationType = lesson.UserLessonSettings.FirstOrDefault()?.MemorizationType ?? LearningMemorizationType.Standard;

            var fromLangCode = lesson.TopicId == SystemTopicIds.Language ? AzureSpeechUtils.GetVoiceDetails(lesson.LanguageDirection?.FromLanguage).LanguageCode : null;
            var toLangCode = lesson.TopicId == SystemTopicIds.Language ? AzureSpeechUtils.GetVoiceDetails(lesson.LanguageDirection?.ToLanguage).LanguageCode : null;

            var cardsWithProgress = await GetCardsWithProgressAsync(userId, lesson, lesson.Cards, memorizationType, fromLangCode, toLangCode, ct);

            List<TeachingMethodsType> teachingMethods = TeachingMethodUtils.GetAvailableTeachingMethods(lesson);

            List<string> tags = new();
            tags.AddRange(lesson.LessonTags.Select(x => x.Tag.Text).ToList());

            var lessonResponse = new LessonResponse()
            {
                Id = lesson.PublicId,
                AuthorId = lesson.User.PublicId,
                Topic = lesson.Topic.Name,
                Title = lesson.Title,
                Description = lesson.Description,
                AuthorName = lesson.User.Id == userId ? "You" : lesson.User.Name,
                AuthorAvatar = lesson.User.PictureUrl,
                TeachingMethods = teachingMethods,
                CreatedAt = lesson.CreatedAt,
                LastRepetitionAt = openedAt,
                IsFavorite = isFavorite,
                Privacy = lesson.Privacy,
                Progress = cardsWithProgress.Length > 0 ? (int)cardsWithProgress.Average(x => x.Progress.Percent) : 0,
                Tags = tags,
                MemorizationType = memorizationType,
                FromLanguage = lesson.LanguageDirection?.FromLanguage ?? string.Empty,
                ToLanguage = lesson.LanguageDirection?.ToLanguage ?? string.Empty,
                LessonImageUrl = lesson.ImageUrl,
                Cards = cardsWithProgress,
            };

            return lessonResponse;
        }

        public async Task UpdateLessonAsync(long userId, UpdateLessonRequest lessonRequest, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicIdAsyncWithDetails(userId, lessonRequest.FromLessonId, ct);

            if (lesson == null || lesson.User.Id != userId)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var topic = await _topicService.GetTopicByNameAsync(lessonRequest.Topic, ct);
            if (topic == null)
                throw new EntityCreationException(DomainErrors.TopicDoesNotExist);

            var normalizedTags = lessonRequest.Tags
                .Select(StringUtils.GetNormilizedTag)
                .Where(x => x.Length >= LessonConstants.MinTagTextLength && x.Length <= LessonConstants.MaxTagTextLength)
                .ToList();
            var currentTags = await _tagRepository.GetOrCreateIdsAsync(normalizedTags, ct);

            var textsToFetch = lessonRequest.Cards
                .SelectMany(x => new[] { x.Term, x.Definition })
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();

            Dictionary<string, Collocation> collocationMap = new();

            if (textsToFetch.Any())
            {
                if (topic.Id == SystemTopicIds.Language)
                    collocationMap = await _collocationService.GetOrCreateMapWithAudioAsync(
                        textsToFetch,
                        AzureSpeechUtils.GetVoiceDetails(lessonRequest.FromLanguage).LanguageCode,
                        AzureSpeechUtils.GetVoiceDetails(lessonRequest.ToLanguage).LanguageCode,
                        ct);
                else
                    collocationMap = await _collocationService.GetOrCreateMapAsync(textsToFetch, ct);
            }

            if (collocationMap.Values.Any(c => c.Id == 0))
                await _unitOfWork.SaveChangesAsync(ct);

            var existingCardsPool = lesson.Cards.ToList();
            var cardsToDelete = new List<Card>();

            int currentIndex = 0;
            foreach (var request in lessonRequest.Cards)
            {
                var termCollocation = !string.IsNullOrWhiteSpace(request.Term) ? collocationMap[request.Term] : null;
                var defCollocation = !string.IsNullOrWhiteSpace(request.Definition) ? collocationMap[request.Definition] : null;

                var exactMatch = existingCardsPool.FirstOrDefault(c =>
                    c.TermId == termCollocation?.Id &&
                    c.DefinitionId == defCollocation?.Id);

                if (exactMatch != null)
                {
                    exactMatch.UpdateDetails(termCollocation?.Id, defCollocation?.Id, request.TermImageUrl, request.DefinitionImageUrl);
                    exactMatch.Index = currentIndex;
                    existingCardsPool.Remove(exactMatch);
                }
                else
                {
                    var newCard = new Card(termCollocation?.Id, defCollocation?.Id, request.TermImageUrl, request.DefinitionImageUrl)
                    {
                        Term = termCollocation,
                        Definition = defCollocation,
                        Lesson = lesson,
                        Index = currentIndex
                    };
                    lesson.Cards.Add(newCard);
                }

                currentIndex++;
            }

            cardsToDelete.AddRange(existingCardsPool);
            if (cardsToDelete.Any())
            {
                foreach (var cardToDelete in cardsToDelete)
                {
                    lesson.Cards.Remove(cardToDelete);
                }
                await _cardRepository.DeleteListAsync(cardsToDelete, ct);
            }

            lesson.UpdateDetails(
                lessonRequest.Title,
                lessonRequest.Description,
                topic.Id,
                lessonRequest.Privacy,
                lessonRequest.ImageUrl,
                lessonRequest.FromLanguage,
                lessonRequest.ToLanguage
            );

            lesson.LessonTags.Clear();
            foreach (var tag in currentTags)
            {
                lesson.LessonTags.Add(new LessonTag(tag) { Lesson = lesson });
            }

            lesson.IsHavePictures = lesson.Cards.Any(c => !string.IsNullOrWhiteSpace(c.TermImageUrl) || !string.IsNullOrWhiteSpace(c.DefinitionImageUrl));
            lesson.HasSentences = CheckIfLessonHasSentences(lesson.Cards);

            if (topic.Id == SystemTopicIds.Language)
                await _audioService.UploadAudioToLessonCards(lesson, ct);

            await _unitOfWork.SaveChangesAsync(ct);
        }

        private static bool CheckIfLessonHasSentences(IEnumerable<Card> cards)
        {
            var cardList = cards as IReadOnlyCollection<Card> ?? cards.ToList();

            if (cardList.Count == 0)
                return false;

            const double minPercentageThreshold = 30.0;

            int sentenceCardsCount = 0;

            foreach (var card in cardList)
            {
                bool termIsSentence = card.Term != null && StringUtils.IsSentence(card.Term.WordsCount);
                bool defIsSentence = card.Definition != null && StringUtils.IsSentence(card.Definition.WordsCount);

                if (termIsSentence || defIsSentence)
                {
                    sentenceCardsCount++;
                }
            }

            double actualPercentage = (double)sentenceCardsCount / cardList.Count * 100;
            Console.WriteLine(actualPercentage >= minPercentageThreshold);
            return actualPercentage >= minPercentageThreshold;
        }

        public async Task MarkerDeleteLessonAsync(long userId, Guid lessonId, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicIdAsync(lessonId, ct);

            if (lesson == null || lesson.User.Id != userId)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            lesson.DeletedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task<string> UpdateLessonImageAsync(long userId, Guid lessonId, Stream image, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicIdAsync(lessonId, ct);

            if (lesson == null || lesson.User.Id != userId)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var imageUrl = await _fileStorageService.UploadImageAsync(image, lessonId.ToString(), UploadType.LessonImage, ct);

            lesson.ImageUrl = imageUrl;
            lesson.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync(ct);
            return imageUrl;
        }

        public async Task<Guid> CopyLessonAsync(long userId, CopyLessonRequest request, CancellationToken ct)
        {
            var sourceLesson = await _lessonRepository.GetByPublicIdAsyncWithDetails(userId, request.LessonId, ct);

            if (sourceLesson == null || (sourceLesson.Privacy == PrivacyType.Private && sourceLesson.UserId != userId))
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            string copyLessonTitle = sourceLesson.Title;
            if (!copyLessonTitle.EndsWith("(Copy)", StringComparison.OrdinalIgnoreCase))
                copyLessonTitle += " (Copy)";
            if (copyLessonTitle.Length > LessonConstants.MaxTitleLength)
                copyLessonTitle = copyLessonTitle.Substring(0, LessonConstants.MaxTitleLength);

            var lastLesson = (await _lessonRepository.GetListByUserIdAsync(userId, 1, ct)).FirstOrDefault();
            if (lastLesson != null &&
                lastLesson.Title == copyLessonTitle &&
                DateTime.UtcNow - lastLesson.CreatedAt < TimeSpan.FromMinutes(1))
            {
                throw new EntityAlreadyExistsException(DomainErrors.DuplicatedLesson);
            }

            var newCards = sourceLesson.Cards
                .Select(c => new Card(
                    c.TermId,
                    c.DefinitionId,
                    c.TermImageUrl,
                    c.DefinitionImageUrl)
                { Index = c.Index })
                .ToList();

            var newTags = sourceLesson.LessonTags
                .Select(t => new LessonTag(t.Tag))
                .ToList();

            var newLessonId = Guid.NewGuid(); ;

            var newLesson = new Lesson(
                newLessonId,
                userId,
                copyLessonTitle,
                sourceLesson.Description,
                sourceLesson.TopicId,
                newCards,
                sourceLesson.LanguageDirection?.FromLanguage,
                sourceLesson.LanguageDirection?.ToLanguage,
                newTags)
            {
                Privacy = PrivacyType.Private,
                ImageUrl = sourceLesson.ImageUrl,
                IsHavePictures = sourceLesson.IsHavePictures,
                HasSentences = sourceLesson.HasSentences
            };

            newCards.ForEach(c => c.Lesson = newLesson);
            newTags.ForEach(t => t.Lesson = newLesson);

            await _lessonRepository.AddAsync(newLesson, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return newLesson.PublicId;
        }
        #endregion

        #region Cards
        private async Task<CardWithProgressResponse[]> GetCardsWithProgressAsync(long userId, Lesson lesson, List<Card> cards, LearningMemorizationType memorizationType,
            string? fromLangCode, string? toLangCode, CancellationToken ct)
        {
            var cardsStatisticsDict = await _cardStatisticsRepository.GetDictionaryForCardsAsync(userId, cards, ct);

            var cardsProgressDict = new Dictionary<long, int>(cards.Count);

            foreach (var card in cards)
            {
                if (cardsStatisticsDict.TryGetValue(card.Id, out var stats))
                {
                    cardsProgressDict[card.Id] = LearningMemorizationTypeHelper.CalculateProgressValue(stats.Stability, memorizationType);
                }
            }

            return cards.Select((card, index) => new CardWithProgressResponse
            {
                Index = index,

                Card = new CardResponse
                {
                    Id = card.Id,
                    Term = card.Term?.Text,
                    Definition = card.Definition?.Text,
                    TermImageUrl = card.TermImageUrl,
                    DefinitionImageUrl = card.DefinitionImageUrl,
                    TermAudioUrl = lesson.TopicId == SystemTopicIds.Language && fromLangCode != null
                        ? card.Term?.CollocationAudios?.FirstOrDefault(a => a.SpeechLanguageCode == fromLangCode)?.Url : null,
                    DefinitionAudioUrl = lesson.TopicId == SystemTopicIds.Language && toLangCode != null
                        ? card.Definition?.CollocationAudios?.FirstOrDefault(a => a.SpeechLanguageCode == toLangCode)?.Url : null,
                    TermWordCount = card.Term?.WordsCount ?? 0,
                    DefinitionWordCount = card.Definition?.WordsCount ?? 0
                },
                Progress = cardsStatisticsDict.TryGetValue(card.Id, out var stats)
                    ? new()
                    {
                        Status = stats.Status,
                        NextRepetitionAt = stats.Due,
                        Stability = stats.Stability,
                        Difficulty = stats.Difficulty,
                        Percent = cardsProgressDict[card.Id]
                    }
                    : new()
            }).ToArray();
        }

        public async Task<List<CardResponse>> GetCardsByLessonIdAsync(long userId, Guid lessonId, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicIdAsyncWithCards(lessonId, ct, userId);

            if (lesson == null)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            if (lesson.Privacy == PrivacyType.Private && lesson.UserId != userId)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var existingSettings = lesson.UserLessonSettings.FirstOrDefault();
            if (existingSettings == null)
            {
                var newSettings = new UserLessonSettings(userId, lesson.Id, DateTime.UtcNow);
                await _lessonRepository.AddUserLessonSettingsAsync(newSettings, ct);
            }
            else
                existingSettings.OpenedAt = DateTime.UtcNow;

            var fromLangCode = AzureSpeechUtils.GetVoiceDetails(lesson.LanguageDirection?.FromLanguage).LanguageCode;
            var toLangCode = AzureSpeechUtils.GetVoiceDetails(lesson.LanguageDirection?.ToLanguage).LanguageCode;

            var cards = lesson.Cards
                .Select(card => new CardResponse()
                {
                    Id = card.Id,
                    Term = card.Term?.Text,
                    Definition = card.Definition?.Text,
                    TermImageUrl = card.TermImageUrl,
                    DefinitionImageUrl = card.DefinitionImageUrl,
                    TermAudioUrl = lesson.TopicId == SystemTopicIds.Language ? card.Term?.CollocationAudios
                            .FirstOrDefault(a => a.SpeechLanguageCode == fromLangCode)?.Url : null,
                    DefinitionAudioUrl = lesson.TopicId == SystemTopicIds.Language ? card.Definition?.CollocationAudios
                            .FirstOrDefault(a => a.SpeechLanguageCode == toLangCode)?.Url : null,
                    TermWordCount = card.Term?.WordsCount ?? 0,
                    DefinitionWordCount = card.Definition?.WordsCount ?? 0
                })
               .ToList();

            await _unitOfWork.SaveChangesAsync(ct);
            return cards;
        }

        public async Task<FsrsSessionResponse> GetFsrsCardsByLessonIdAsync(long userId, GetFsrsCardsRequest request, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GeByPublicIdForFsrs(request.lessonId, userId, ct);
            if (lesson == null) throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var existingUserLessonSettings = lesson.UserLessonSettings.FirstOrDefault();
            var existingUserSettings = lesson.User.UserSettings;

            if (existingUserLessonSettings == null)
            {
                existingUserLessonSettings = new UserLessonSettings(userId, lesson.Id, DateTime.UtcNow);
                await _lessonRepository.AddUserLessonSettingsAsync(existingUserLessonSettings, ct);
            }
            else
                existingUserLessonSettings.OpenedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            double quota = 15;

            if (!request.isQuotaIgnored)
            {
                var dailyQuota = existingUserLessonSettings.DailyQuota ?? existingUserSettings?.DefaultDailyQuota ?? 15;

                if (existingUserLessonSettings.CurrentQuota >= dailyQuota)
                    throw new QuotaFulfilledException("");

                quota = dailyQuota - existingUserLessonSettings.CurrentQuota;
            }

            var memorizationType = existingUserLessonSettings?.MemorizationType ?? LearningMemorizationType.Standard;

            var fromLangCode = lesson.TopicId == SystemTopicIds.Language ? AzureSpeechUtils.GetVoiceDetails(lesson.LanguageDirection?.FromLanguage).LanguageCode : null;
            var toLangCode = lesson.TopicId == SystemTopicIds.Language ? AzureSpeechUtils.GetVoiceDetails(lesson.LanguageDirection?.ToLanguage).LanguageCode : null;

            var cardWithProgress = await GetCardsWithProgressAsync(userId, lesson, lesson.Cards, memorizationType, fromLangCode, toLangCode, ct);

            if (cardWithProgress.All(x => x.Progress.NextRepetitionAt > DateTime.UtcNow))
                throw new AllCardsStudiedException("");

            var repeatedCards = new List<CardWithProgressResponse>();
            var newCards = new List<CardWithProgressResponse>();

            foreach (var card in cardWithProgress.Where(x => x.Progress.NextRepetitionAt < DateTime.UtcNow))
            {
                repeatedCards.Add(card);
                quota -= FsrsConstants.RepeatedCoefficient;
            }

            if (quota > 0)
            {
                var availableNewCards = cardWithProgress.Where(x => x.Progress.Status == CardProgressStatusType.New).ToArray();
                ArrayUtils.Shuffle(availableNewCards);

                foreach (var card in availableNewCards)
                {
                    if (quota <= 0) break;
                    newCards.Add(card);
                    quota -= FsrsConstants.NewCoefficient;
                }
            }

            var relearningCards = repeatedCards.Where(x => x.Progress.Status == CardProgressStatusType.Relearning).ToList();
            newCards.AddRange(relearningCards);
            repeatedCards = repeatedCards.Where(x => x.Progress.Status != CardProgressStatusType.Relearning).ToList();

            var teachingMethods = TeachingMethodUtils.CalculateTeachingMethods(repeatedCards.Concat(newCards).ToList());

            const int newCardsChunk = 3;
            const int repeatedCardsChunk = 4;

            int newIndex = 0, repeatedIndex = 0;
            var resultCards = new List<CardFsrsTeachingResponse>();

            while (newIndex < newCards.Count || repeatedIndex < repeatedCards.Count)
            {
                var newCardRange = newCards.Skip(newIndex).Take(newCardsChunk).ToList();
                var repeatedCardRange = repeatedCards.Skip(repeatedIndex).Take(repeatedCardsChunk).ToList();

                resultCards.AddRange(newCardRange.Select(x => GetCardFsrsTeaching(x, TeachingMethodsType.FlashCards)));
                resultCards.AddRange(repeatedCardRange.Select(x => GetCardFsrsTeaching(x, teachingMethods[x])));
                resultCards.AddRange(newCardRange.Select(x => GetCardFsrsTeaching(x, teachingMethods[x])));

                newIndex += newCardsChunk;
                repeatedIndex += repeatedCardsChunk;
            }

            var allCards = lesson.Cards.Select(card => new CardResponse
            {
                Id = card.Id,
                Term = card.Term?.Text,
                Definition = card.Definition?.Text,
                TermImageUrl = card.TermImageUrl,
                DefinitionImageUrl = card.DefinitionImageUrl,
                TermAudioUrl = lesson.TopicId == SystemTopicIds.Language && fromLangCode != null
                    ? card.Term?.CollocationAudios?.FirstOrDefault(a => a.SpeechLanguageCode == fromLangCode)?.Url : null,
                DefinitionAudioUrl = lesson.TopicId == SystemTopicIds.Language && toLangCode != null
                    ? card.Definition?.CollocationAudios?.FirstOrDefault(a => a.SpeechLanguageCode == toLangCode)?.Url : null,
                TermWordCount = card.Term?.WordsCount ?? 0,
                DefinitionWordCount = card.Definition?.WordsCount ?? 0

            }).ToList();

            return new FsrsSessionResponse
            {
                Queue = resultCards,
                AllCards = allCards
            };
        }

        private CardFsrsTeachingResponse GetCardFsrsTeaching(CardWithProgressResponse cardWithProgress, TeachingMethodsType teachingMethodsType)
        {
            return new CardFsrsTeachingResponse()
            {
                Card = cardWithProgress.Card,
                Status = cardWithProgress.Progress.Status,
                TeachingMethod = teachingMethodsType
            };
        }

        public async Task<List<CardForSearchResponse>> GetCardsForSearchRequestAsync(long userId, SearchRequest request, CancellationToken ct)
        {
            var statistics = await _cardStatisticsRepository.GetBySearchRequestAsync(userId, request, ct);

            return statistics
                .Select(stats => new CardForSearchResponse
                {
                    Card = new CardResponse
                    {
                        Id = stats.Card!.Id,

                        Term = stats.Card.Term?.Text ?? string.Empty,
                        Definition = stats.Card.Definition?.Text ?? string.Empty,

                        TermImageUrl = stats.Card.TermImageUrl,
                        DefinitionImageUrl = stats.Card.DefinitionImageUrl,

                        TermAudioUrl = stats.Card.Term?.CollocationAudios
                            .FirstOrDefault()?.Url,

                        DefinitionAudioUrl = stats.Card.Definition?.CollocationAudios
                            .FirstOrDefault()?.Url,

                        TermWordCount = stats.Card.Term?.WordsCount ?? 0,
                        DefinitionWordCount = stats.Card.Definition?.WordsCount ?? 0
                    },

                    HasStatistic = request.InteractedOnly,

                    Progress = request.InteractedOnly ? LearningMemorizationTypeHelper.CalculateProgressValue(stats.Stability, stats.Card.Lesson.UserLessonSettings.FirstOrDefault()?.MemorizationType ?? LearningMemorizationType.Standard) : 0,

                    Due = stats.Due,

                    LessonId = request.InteractedOnly ? stats.Card!.Lesson.PublicId : null,
                })
                .ToList();
        }
        #endregion

        #region Draft
        public async Task AddOrUpdateDraftAsync(long userId, AddLessonDraftRequest request, CancellationToken ct)
        {
            LessonDraft? lessonDraft = null;

            if (request.Id != null)
            {
                lessonDraft = await _lessonDraftRepository.GetByIdAsync(request.Id.Value, ct);

                if (lessonDraft == null || lessonDraft.UserId != userId)
                    throw new EntityNotFoundException("Lesson draft not found.");
            }

            if (lessonDraft == null)
            {
                lessonDraft = new LessonDraft(userId);
                await _lessonDraftRepository.AddAsync(lessonDraft, ct);
            }

            var draftCards = request.Cards.Select(x => new DraftCard()
            {
                Term = x.Term,
                Definition = x.Definition,
                TermImageUrl = x.TermImageUrl,
                DefinitionImageUrl = x.DefinitionImageUrl,
            }).ToList();

            lessonDraft.Title = request.Title;
            lessonDraft.Description = request.Description;
            lessonDraft.Topic = request.Topic;
            lessonDraft.Cards = draftCards;
            lessonDraft.Tags = request.Tags;
            lessonDraft.Privacy = request.Privacy;
            lessonDraft.FromLanguage = request.FromLanguage;
            lessonDraft.ToLanguage = request.ToLanguage;

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task<LessonDraftResponse?> GetDraftAsync(long userId, Guid draftId, CancellationToken ct)
        {
            if (draftId == Guid.Empty) return null;

            var draft = await _lessonDraftRepository.GetByIdAsync(draftId, ct);

            if (draft == null || draft.UserId != userId)
                return null;

            return new LessonDraftResponse()
            {
                Id = draft.Id,
                Title = draft.Title,
                Description = draft.Description,
                Topic = draft.Topic,
                Cards = draft.Cards,
                Tags = draft.Tags,
                Privacy = draft.Privacy,
                FromLanguage = draft.FromLanguage,
                ToLanguage = draft.ToLanguage
            };
        }

        public async Task DeleteDraftAsync(long userId, Guid draftId, CancellationToken ct)
        {
            var draft = await _lessonDraftRepository.GetByIdAsync(draftId, ct);

            if (draft == null || draft.UserId != userId)
                throw new EntityNotFoundException("Lesson draft not found.");

            await _lessonDraftRepository.DeleteAsync(draft, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }
        #endregion

        #region LessonsList
        public async Task<List<LessonsShortListResponse>> GetLessonsShortListByMeAsync(long userId, int? limit, CancellationToken ct)
        {
            var lessons = await _lessonRepository.GetListByUserIdAsync(userId, userId, limit, LessonSortType.Newest, ct);
            return await ShortListResponseProcess(userId, lessons, ct);
        }

        public async Task<List<LessonsShortListResponse>> GetLessonsShortListByUserIdAsync(long userId, GetUserShortListRequest request, CancellationToken ct)
        {
            var fromUser = await _userRepository.GetByPublicIdAsync(request.UserId, ct);

            if (fromUser == null)
                throw new EntityNotFoundException(DomainErrors.UserDoesNotExist);

            var lessons = await _lessonRepository.GetListByUserIdAsync(userId, fromUser.Id, request.Limit, request.SortType, ct);
            return await ShortListResponseProcess(userId, lessons, ct);
        }

        public async Task<List<LessonsShortListResponse>> GetLessonsShortListByTitleAsync(long userId, SearchRequest searchRequest, CancellationToken ct)
        {
            var lessons = await _lessonRepository.GetListByTitleAsync(userId, searchRequest, ct);
            return await ShortListResponseProcess(userId, lessons, ct);
        }

        public async Task<List<LessonsShortListResponse>> GetLessonsShortListByIdsAsync(long userId, List<Guid> ids, CancellationToken ct)
        {
            var lessons = await _lessonRepository.GetListByIdsAsync(userId, ids, ct);

            lessons = lessons.Where(x => x.UserId == userId || x.Privacy == PrivacyType.Public).ToList();

            return await ShortListResponseProcess(userId, lessons, ct);
        }

        public async Task<List<LessonsShortListResponse>> GetDraftsShortListByUserIdAsync(long userId, int? limit, CancellationToken ct)
        {
            var lessonsDrafts = await _lessonRepository.GetDraftsListByUserIdAsync(userId, limit, ct);

            List<LessonsShortListResponse> lessonsDraftShortResponses = lessonsDrafts.Select(x =>
            {
                return
                new LessonsShortListResponse()
                {
                    Id = x.Id,
                    Title = x.Title,
                    OpenedAt = x.CreatedAt,
                    Topic = x.Topic
                };
            }).ToList();

            return lessonsDraftShortResponses;
        }

        public async Task<List<LessonsShortListResponse>> GetFavoriteLessonsShortListByUserIdAsync(long userId, int? limit, CancellationToken ct)
        {
            var lessons = await _lessonRepository.GetFavoriteListAsync(userId, limit, ct);
            return await ShortListResponseProcess(userId, lessons, ct);
        }

        public async Task<List<LessonsShortListResponse>> GetLatestLessonsShortListByUserIdAsync(long userId, int? limit, CancellationToken ct)
        {
            var lessons = await _lessonRepository.GetLatestListByUserIdAsync(userId, limit, ct);
            return await ShortListResponseProcess(userId, lessons, ct);
        }

        public async Task<List<LessonsShortListResponse>> GetAllTimePopularLessonsShortListAsync(long userId, int? limit, CancellationToken ct)
        {
            var lessons = await _lessonRepository.GetPopularListAsync(userId, limit, ct);
            return await ShortListResponseProcess(userId, lessons, ct);
        }

        public async Task<List<LessonsShortListResponse>> GetWeekPopularLessonsShortListAsync(long userId, int? limit, CancellationToken ct)
        {
            var lessons = await _lessonRepository.GetWeekPopularListAsync(userId, limit, ct);
            return await ShortListResponseProcess(userId, lessons, ct);
        }

        private async Task<List<LessonsShortListResponse>> ShortListResponseProcess(long userId, List<Lesson> lessons, CancellationToken ct)
        {
            if (lessons == null || lessons.Count == 0)
                return new List<LessonsShortListResponse>();

            var allCards = lessons.SelectMany(l => l.Cards).ToList();
            var cardsStatisticsDict = await _cardStatisticsRepository.GetStabilityDictionaryForCardsAsync(userId, allCards, ct);

            List<LessonsShortListResponse> lessonsShortResponses = lessons.Select(x =>
            {
                var memorizationType = x.UserLessonSettings.FirstOrDefault()?.MemorizationType ?? LearningMemorizationType.Standard;

                var lessonStabilities = new List<double>(x.Cards.Count);
                foreach (var card in x.Cards)
                {
                    if (cardsStatisticsDict.TryGetValue(card.Id, out var stability))
                        lessonStabilities.Add(stability);
                    else
                        lessonStabilities.Add(0);
                }

                var progress = LearningMemorizationTypeHelper.CalculateProgressValue(lessonStabilities, memorizationType);

                var openedAt = x.UserLessonSettings.FirstOrDefault()?.OpenedAt ?? null;

                return
                new LessonsShortListResponse()
                {
                    Id = x.PublicId,
                    Title = x.Title,
                    Description = x.Description,
                    Topic = x.Topic.Name,
                    CardsCount = x.Cards.Count,
                    ImageUrl = x.ImageUrl,
                    Progress = progress,
                    IsHavePictures = x.IsHavePictures,
                    CreatedAt = x.CreatedAt,
                    OpenedAt = openedAt
                };
            }).ToList();

            return lessonsShortResponses;
        }

        #endregion

        #region UserLessonSettings

        //Видалити в майбутньому
        public async Task EmitateActivityAsync(int count, CancellationToken ct)
        {
            Random random = new Random();
            List<int> lessonIds = new List<int>();

            for (int i = 0; i < count; i++)
                lessonIds.Add(random.Next(45, 89));

            foreach (var id in lessonIds)
            {
                int userId = random.Next(4, 7);
                var lesson = await _lessonRepository.GetByIdAsyncWithUserSettings(id, userId, ct);

                var existingSettings = lesson.UserLessonSettings.FirstOrDefault();
                if (existingSettings == null)
                {
                    var newSettings = new UserLessonSettings(userId, lesson.Id, DateTime.UtcNow);
                    await _lessonRepository.AddUserLessonSettingsAsync(newSettings, ct);
                }
                else
                    existingSettings.OpenedAt = DateTime.UtcNow;

                await _unitOfWork.SaveChangesAsync(ct);
            }
        }

        public async Task AddLessonMemorizationAsync(long userId, UpdateLearningMemorizationRequest request, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicIdAsyncWithUserSettings(request.LessonId, userId, ct);

            if (lesson == null)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var existingSettings = lesson.UserLessonSettings.FirstOrDefault();
            if (existingSettings == null)
            {
                var newSettings = new UserLessonSettings(userId, lesson.Id, request.MemorizationType);
                await _lessonRepository.AddUserLessonSettingsAsync(newSettings, ct);
            }
            else
                existingSettings.MemorizationType = request.MemorizationType;

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task UpdateFavoriteAsync(long userId, UpdateFavoriteRequest request, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicIdAsyncWithUserSettings(request.LessonId, userId, ct);

            if (lesson == null)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var existingSettings = lesson.UserLessonSettings.FirstOrDefault();
            if (existingSettings == null)
            {
                var newSettings = new UserLessonSettings(userId, lesson.Id) { IsFavorite = request.IsFavorite };
                await _lessonRepository.AddUserLessonSettingsAsync(newSettings, ct);
            }
            else
                existingSettings.IsFavorite = request.IsFavorite;

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task AddCurrentQuoteAsync(long userId, long lessonId, double quote, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByIdAsyncWithUserSettings(lessonId, userId, ct);

            if (lesson == null)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var existingSettings = lesson.UserLessonSettings.FirstOrDefault();
            if (existingSettings == null)
            {
                var newSettings = new UserLessonSettings(userId, lesson.Id)
                {
                    CurrentQuota = quote
                };

                await _lessonRepository.AddUserLessonSettingsAsync(newSettings, ct);
            }
            else
            {
                Console.WriteLine($"BEFORE: {existingSettings.CurrentQuota}");
                existingSettings.CurrentQuota += quote;
                Console.WriteLine($"AFTER: {existingSettings.CurrentQuota}");
            }

            await _unitOfWork.SaveChangesAsync(ct);
            Console.WriteLine("SAVED TO DB!");
        }

        public async Task UpdateLessonScoresAsync(CancellationToken ct)
        {
            await _lessonRepository.UpdateAllScoresAsync(ct);
        }
        #endregion
    }
}
