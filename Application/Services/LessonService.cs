using Application.DTOs.Audio;
using Application.DTOs.Cards.Request;
using Application.DTOs.Cards.Responses;
using Application.DTOs.External.FileStorage;
using Application.DTOs.Internal;
using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
using Application.DTOs.Search.Requests;
using Application.Interfaces.Events;
using Application.Interfaces.External;
using Application.Interfaces.Internal;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using DocumentFormat.OpenXml.Office2016.Excel;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Domain.Events;
using Domain.Exceptions;
using Domain.ValueObjects;
using Infrastructure.Persistence.Repositories;
using System.Reflection.Emit;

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
        ILessonPrivacyService _privacyService;
        ICollocationAudioQueue _audioQueue;
        IDomainEventPublisher _eventPublisher;
        IUserTimezoneContext _timezoneContext;
        IJwtService _jwtService;

        public LessonService(ILessonRepository lessonRepository, ICollocationService collocationService, ITopicService topicService, IUserAuthRepository userAuthRepository,
            ICardStatisticsRepository cardStatisticsRepository, IUnitOfWork unitOfWork, ITagRepository tagRepository, ILessonDraftRepository lessonDraftRepository,
            IFileStorageService fileStorageService, ICardRepository cardRepository, IUserRepository userRepository, ILessonPrivacyService privacyService,
            ICollocationAudioQueue collocationAudioQueue, IDomainEventPublisher eventPublisher, IUserTimezoneContext timezoneContext, IJwtService jwtService)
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
            _cardRepository = cardRepository;
            _userRepository = userRepository;
            _privacyService = privacyService;
            _audioQueue = collocationAudioQueue;
            _eventPublisher = eventPublisher;
            _timezoneContext = timezoneContext;
            _jwtService = jwtService;
        }

        #region Lessons
        public async Task<Guid> AddAsync(long userId, AddLessonRequest lessonRequest, CancellationToken ct)
        {
            try
            {
                if (lessonRequest.FromDraftId != null)
                    await DeleteDraftAsync(userId, lessonRequest.FromDraftId.Value, ct);

                var lastLesson = (await _lessonRepository.GetListByUserIdAsync(userId, 1, ct)).FirstOrDefault();
                if (lastLesson != null &&
                    lastLesson.Title == lessonRequest.Title &&
                    DateTime.UtcNow - lastLesson.UpdatedAt < TimeSpan.FromMinutes(1))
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
                    lessonRequest.Privacy,
                    lessonRequest.Password,
                    lessonRequest.FromLanguage,
                    lessonRequest.ToLanguage,
                    lessonTags
                )
                {
                    ImageUrl = lessonRequest.ImageUrl ?? string.Empty,
                    IsHavePictures = isHasImage,
                    HasSentences = isLessonHasSentences,
                    CardsCount = cards.Count,
                };

                cards.ForEach(c => c.Lesson = lesson);
                lessonTags.ForEach(t => t.Lesson = lesson);

                var isGenerateTokenValide = false;
                if (lessonRequest.GenerationToken != null)
                    isGenerateTokenValide = _jwtService.TryValidateLessonGenerationToken(lessonRequest.GenerationToken, userId, "ai_generator");

                await _lessonRepository.AddAsync(lesson, ct);

                await _eventPublisher.PublishAsync(new LessonCreatedEvent(userId, lesson.Title, lesson.LanguageDirection, isGenerateTokenValide), ct);

                await _unitOfWork.SaveChangesAsync(ct);

                if (topic.Id == SystemTopicIds.Language)
                {
                    var termIds = lessonRequest.Cards.Where(c => !c.SkipTermAudio && !string.IsNullOrWhiteSpace(c.Term))
                        .Select(c => collocationMap[c.Term!].Id).Distinct().ToList();
                    var defIds = lessonRequest.Cards.Where(c => !c.SkipDefinitionAudio && !string.IsNullOrWhiteSpace(c.Definition))
                        .Select(c => collocationMap[c.Definition!].Id).Distinct().ToList();

                    if (termIds.Any() || defIds.Any())
                    {
                        await _audioQueue.EnqueueAsync(new CollocationAudioJob(termIds, defIds, lessonRequest.FromLanguage, lessonRequest.ToLanguage), ct);
                    }
                }

                if (lessonRequest.Privacy == PrivacyType.ByUsername && lessonRequest.AccessUsers.Any())
                {
                    var userIds = await _userRepository.GetIdsByPublicIdsAsync(lessonRequest.AccessUsers, ct);
                    var userLessonAccesses = userIds.Select(x => new UserLessonAccess(x, lesson.Id)).ToList();
                    await _privacyService.AddUsersAccessAsync(userLessonAccesses, ct);
                }

                return lesson.PublicId;
            }
            catch (Exception ex) when (ex is EntityCreationException or EntityAlreadyExistsException)
            {
                await _eventPublisher.PublishAsync(new LessonErrorEvent(userId), ct);
                await _unitOfWork.SaveChangesAsync(ct);
                throw;
            }
        }

        public async Task<LessonResponse> GetLessonByIdAsync(long userId, Guid lessonId, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicWithDetailsAsync(userId, lessonId, ct);

            if (lesson == null)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            bool hasAccess = _privacyService.HasAccess(userId, lesson);

            if (!hasAccess && lesson.Privacy == PrivacyType.ByLink)
            {
                var userAccess = new UserLessonAccess(userId, lesson.Id);

                lesson.UserLessonAccess.Add(userAccess);
                await _privacyService.AddUserAccessAsync(userAccess, ct);

                hasAccess = true;
            }

            if (!hasAccess)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var userLessonSettings = lesson.UserLessonSettings.FirstOrDefault();
            var openedAt = userLessonSettings?.OpenedAt;
            var isFavorite = userLessonSettings?.IsFavorite ?? false;
            var deadline = userLessonSettings?.Deadline;

            var fromLangCode = lesson.TopicId == SystemTopicIds.Language
                ? AzureSpeechUtils.GetVoiceDetails(lesson.LanguageDirection?.FromLanguage).LanguageCode
                : null;
            var toLangCode = lesson.TopicId == SystemTopicIds.Language
                ? AzureSpeechUtils.GetVoiceDetails(lesson.LanguageDirection?.ToLanguage).LanguageCode
                : null;

            var cardsWithProgress = await GetCardsWithProgressAsync(userId, lesson, lesson.Cards, deadline, fromLangCode, toLangCode, ct);

            List<TeachingMethodsType> teachingMethods = TeachingMethodUtils.GetAvailableTeachingMethods(lesson);
            List<string> tags = lesson.LessonTags.Select(x => x.Tag.Text).ToList();

            TitleGuidResponse? copyFrom = null;
            if (lesson.CopyFrom != null && lesson.CopyFrom.Privacy == PrivacyType.Public)
            {
                copyFrom = new TitleGuidResponse { Guid = lesson.CopyFrom.PublicId, Title = lesson.CopyFrom.Title };
            }

            FsrsProgressPercentDto? fsrsProgressPercent = null;
            if (cardsWithProgress.Length > 0)
            {
                int totalCards = cardsWithProgress.Length;
                int reviewCount = 0;
                int learningCount = 0;
                int relearningCount = 0;

                foreach (var item in cardsWithProgress)
                {
                    switch (item.Progress.Status)
                    {
                        case CardProgressStatusType.Review:
                            reviewCount++;
                            break;
                        case CardProgressStatusType.Learning:
                            learningCount++;
                            break;
                        case CardProgressStatusType.Relearning:
                            relearningCount++;
                            break;
                    }
                }

                fsrsProgressPercent = new FsrsProgressPercentDto
                {
                    FsrsReview = (int)Math.Round((double)reviewCount / totalCards * 100),
                    FsrsLearning = (int)Math.Round((double)learningCount / totalCards * 100),
                    FsrsRelearning = (int)Math.Round((double)relearningCount / totalCards * 100)
                };
            }

            DeadlineProgressPercentDto? deadlineProgressPercent = null;
            if (deadline.HasValue)
            {
                int progressPercent = cardsWithProgress.Length > 0
                    ? (int)cardsWithProgress.Average(x => x.Progress.DeadlineProgressPercent ?? 0)
                    : 0;

                deadlineProgressPercent = new DeadlineProgressPercentDto
                {
                    Deadline = deadline.Value,
                    ProgressPercent = progressPercent
                };
            }

            DateTime? fsrsRecommendedTime = null;
            if (openedAt != null)
            {
                var userSettings = await _userRepository.GetUserSettingsAsync(userId, ct);

                if (userSettings is { IsShowTimeNextSession: true })
                {
                    var now = DateTime.UtcNow;
                    var serviceTime = userSettings.GetRecommendedNextSessionTime(now);

                    bool hasNewCards = cardsWithProgress.Any(c => c.Progress.NextRepetitionAt == null);

                    if (hasNewCards)
                        fsrsRecommendedTime = serviceTime;
                    else
                    {
                        DateTime? minCardDue = null;
                        foreach (var card in cardsWithProgress)
                        {
                            var due = card.Progress.NextRepetitionAt;
                            if (due.HasValue && (!minCardDue.HasValue || due.Value < minCardDue.Value))
                                minCardDue = due.Value;
                        }

                        if (minCardDue.HasValue && minCardDue.Value > now)
                            fsrsRecommendedTime = serviceTime.HasValue && serviceTime.Value > minCardDue.Value
                                ? serviceTime.Value
                                : minCardDue.Value;
                        else
                            fsrsRecommendedTime = serviceTime;
                    }
                }
            }

            return new LessonResponse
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
                Tags = tags,
                FromLanguage = lesson.LanguageDirection?.FromLanguage ?? string.Empty,
                ToLanguage = lesson.LanguageDirection?.ToLanguage ?? string.Empty,
                LessonImageUrl = lesson.ImageUrl,
                Cards = cardsWithProgress,
                IsAuthor = lesson.User.Id == userId,
                TitleGuidResponse = copyFrom,
                FsrsRecommendedTime = fsrsRecommendedTime,
                FsrsProgressPercent = fsrsProgressPercent,
                DeadlineProgressPercent = deadlineProgressPercent,
                DeadlineDate = userLessonSettings?.Deadline,
                IsEnergyIgnore = userLessonSettings?.IsEnergyIgnored ?? false,
            };
        }

        public async Task UpdateLessonAsync(long userId, UpdateLessonRequest lessonRequest, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicWithDetailsAsync(userId, lessonRequest.FromLessonId, ct);

            if (lesson == null || lesson.User.Id != userId)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var changeDetector = LessonChangeDetector.Capture(lesson);
            var beforePrivacy = lesson.Privacy;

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

                    if (!request.SkipTermAudio) exactMatch.UpdateCustomAudio(CardSideType.Term, null);

                    if (!request.SkipDefinitionAudio) exactMatch.UpdateCustomAudio(CardSideType.Definition, null);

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

            lesson.CardsCount = lesson.Cards.Count;

            lesson.UpdateDetails(
                lessonRequest.Title,
                lessonRequest.Description,
                topic.Id,
                lessonRequest.Privacy,
                lessonRequest.Password,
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

            List<long>? updatedAccessUserIds = lessonRequest.Privacy == PrivacyType.ByUsername ? await _userRepository.GetIdsByPublicIdsAsync(lessonRequest.AccessUsers, ct) : null;

            var isOnlyTitleChanged = changeDetector.IsOnlyTitleChanged(lesson, updatedAccessUserIds);
            await _eventPublisher.PublishAsync(new LessonEditedEvent(userId, isOnlyTitleChanged), ct);

            await _unitOfWork.SaveChangesAsync(ct);

            if (topic.Id == SystemTopicIds.Language)
            {
                var termIds = lessonRequest.Cards.Where(c => !c.SkipTermAudio && !string.IsNullOrWhiteSpace(c.Term))
                    .Select(c => collocationMap[c.Term!].Id).Distinct().ToList();

                var defIds = lessonRequest.Cards.Where(c => !c.SkipDefinitionAudio && !string.IsNullOrWhiteSpace(c.Definition))
                    .Select(c => collocationMap[c.Definition!].Id).Distinct().ToList();

                if (termIds.Any() || defIds.Any())
                {
                    await _audioQueue.EnqueueAsync(new CollocationAudioJob(termIds, defIds, lessonRequest.FromLanguage, lessonRequest.ToLanguage), ct);
                }
            }

            if (lesson.Privacy != PrivacyType.ByUsername && beforePrivacy == PrivacyType.ByUsername
               || lesson.Privacy != PrivacyType.ByPassword && beforePrivacy == PrivacyType.ByPassword
               || lesson.Privacy != PrivacyType.ByLink && beforePrivacy == PrivacyType.ByLink)
                await ClearAccess(userId, lesson, ct);

            if (lessonRequest.Privacy == PrivacyType.ByUsername)
            {
                await UpdateAccessAsync(lesson, lessonRequest.AccessUsers, ct);
            }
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
            var sourceLesson = await _lessonRepository.GetByPublicWithDetailsAsync(userId, request.LessonId, ct);

            if (sourceLesson == null || !_privacyService.HasAccess(userId, sourceLesson))
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            if (sourceLesson.UserId != userId || sourceLesson.Privacy != PrivacyType.Public)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            const string suffix = " (Copy)";
            string copyLessonTitle = sourceLesson.Title;

            if (!copyLessonTitle.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
            {
                int maxBaseLength = LessonConstants.MaxTitleLength - suffix.Length;
                if (copyLessonTitle.Length > maxBaseLength)
                    copyLessonTitle = copyLessonTitle.Substring(0, maxBaseLength);

                copyLessonTitle += suffix;
            }

            var lastLesson = (await _lessonRepository.GetListByUserIdAsync(userId, 1, ct)).FirstOrDefault();
            if (lastLesson != null &&
                lastLesson.Title == copyLessonTitle &&
                DateTime.UtcNow - lastLesson.UpdatedAt < TimeSpan.FromMinutes(1))
            {
                throw new EntityAlreadyExistsException(DomainErrors.CopyPrivacyExeption);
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
                PrivacyType.Private,
                null,
                sourceLesson.LanguageDirection?.FromLanguage,
                sourceLesson.LanguageDirection?.ToLanguage,
                newTags)
            {
                ImageUrl = sourceLesson.ImageUrl,
                IsHavePictures = sourceLesson.IsHavePictures,
                HasSentences = sourceLesson.HasSentences,
                CardsCount = newCards.Count,
                CopyFromId = sourceLesson.Id
            };

            newCards.ForEach(c => c.Lesson = newLesson);
            newTags.ForEach(t => t.Lesson = newLesson);

            await _lessonRepository.AddAsync(newLesson, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return newLesson.PublicId;
        }
        #endregion

        #region Cards
        private async Task<CardWithProgressResponse[]> GetCardsWithProgressAsync(long userId, Lesson lesson, List<Card> cards, DateOnly? deadline,
            string? fromLangCode, string? toLangCode, CancellationToken ct)
        {
            var cardsStatisticsDict = await _cardStatisticsRepository.GetDictionaryForCardsAsync(userId, cards, ct);
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            return cards.Select((card, index) =>
            {
                bool hasStats = cardsStatisticsDict.TryGetValue(card.Id, out var stats);

                return new CardWithProgressResponse
                {
                    Index = index,

                    Card = new CardResponse
                    {
                        Id = card.Id,
                        Term = card.Term?.Text,
                        Definition = card.Definition?.Text,
                        TermImageUrl = card.TermImageUrl,
                        DefinitionImageUrl = card.DefinitionImageUrl,
                        TermAudioUrl = card.CustomTermAudioUrl
                            ?? (lesson.TopicId == SystemTopicIds.Language && fromLangCode != null
                                ? card.Term?.CollocationAudios?.FirstOrDefault(a => a.SpeechLanguageCode == fromLangCode)?.Url
                                : null),
                        DefinitionAudioUrl = card.CustomDefinitionAudioUrl
                            ?? (lesson.TopicId == SystemTopicIds.Language && toLangCode != null
                                ? card.Definition?.CollocationAudios?.FirstOrDefault(a => a.SpeechLanguageCode == toLangCode)?.Url
                                : null),
                        IsCustomTermAudio = !string.IsNullOrEmpty(card.CustomTermAudioUrl),
                        IsCustomDefinitionAudio = !string.IsNullOrEmpty(card.CustomDefinitionAudioUrl),
                        TermWordCount = card.Term?.WordsCount ?? 0,
                        DefinitionWordCount = card.Definition?.WordsCount ?? 0
                    },

                    Progress = hasStats
                        ? new CardProgressResponse
                        {
                            Status = stats!.Status,
                            NextRepetitionAt = stats.Due,
                            Stability = stats.Stability,
                            Difficulty = stats.Difficulty,
                            DeadlineProgressPercent = FsrsDeadlineHelper.CalculateProgressValue(stats.Stability, deadline, today)
                        }
                        : new CardProgressResponse
                        {
                            DeadlineProgressPercent = deadline.HasValue ? 0 : null
                        }
                };
            }).ToArray();
        }

        public async Task<List<CardResponse>> GetCardsByLessonIdAsync(long userId, Guid lessonId, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicIdAsyncWithCards(lessonId, ct, userId);

            if (lesson == null)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            if (!_privacyService.HasAccess(userId, lesson))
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
                    TermAudioUrl = card.CustomTermAudioUrl
                        ?? (lesson.TopicId == SystemTopicIds.Language && fromLangCode != null
                            ? card.Term?.CollocationAudios?.FirstOrDefault(a => a.SpeechLanguageCode == fromLangCode)?.Url
                            : null),

                    DefinitionAudioUrl = card.CustomDefinitionAudioUrl
                        ?? (lesson.TopicId == SystemTopicIds.Language && toLangCode != null
                            ? card.Definition?.CollocationAudios?.FirstOrDefault(a => a.SpeechLanguageCode == toLangCode)?.Url
                            : null),
                    IsCustomTermAudio = !string.IsNullOrEmpty(card.CustomTermAudioUrl),
                    IsCustomDefinitionAudio = !string.IsNullOrEmpty(card.CustomDefinitionAudioUrl),
                    TermWordCount = card.Term?.WordsCount ?? 0,
                    DefinitionWordCount = card.Definition?.WordsCount ?? 0
                })
               .ToList();

            await _unitOfWork.SaveChangesAsync(ct);
            return cards;
        }

        public async Task<FsrsSessionResponse> GetFsrsCardsByLessonIdAsync(long userId, GetFsrsCardsRequest request, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GeByPublicIdForFsrs(request.contentId, userId, DateOnly.FromDateTime(DateTime.UtcNow), ct);

            if (lesson == null || !_privacyService.HasAccess(userId, lesson))
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var now = DateTime.UtcNow;
            var today = DateOnly.FromDateTime(now);

            var userLessonSettings = lesson.UserLessonSettings.FirstOrDefault();
            var userSettings = await _userRepository.GetUserSettingsAsync(userId, ct);

            if (userSettings == null)
            {
                userSettings = new UserSettings(userId, FsrsConstants.DefaultDailyEnergy);
                await _userRepository.AddUserSettingsAsync(userSettings, ct);
            }
            else
            {
                userSettings.ResetDailyEnergyIfNeeded(today);
            }

            if (userLessonSettings == null)
            {
                userLessonSettings = new UserLessonSettings(userId, lesson.Id, now);
                await _lessonRepository.AddUserLessonSettingsAsync(userLessonSettings, ct);
            }
            else
            {
                userLessonSettings.OpenedAt = now;
            }

            var effectiveDailyEnergy = userSettings.DailyEnergy;
            var remainingDailyEnergy = Math.Max(0, effectiveDailyEnergy - userSettings.CurrentEnergy);

            double sessionEnergy = FsrsConstants.MaxSessionEnergy;

            if (userSettings.CurrentEnergy == 0 && effectiveDailyEnergy <= 20)
            {
                sessionEnergy = effectiveDailyEnergy;
            }

            if (!userSettings.IsEnergyIgnored && !userLessonSettings.IsEnergyIgnored)
            {
                sessionEnergy = Math.Min(sessionEnergy, remainingDailyEnergy);
            }

            bool isEnergyIgnored = userSettings.IsEnergyIgnored || userLessonSettings.IsEnergyIgnored;

            if (!isEnergyIgnored)
            {
                var todayLessonActivity = lesson.UserLessonActivities.FirstOrDefault();
                double lessonEnergySpentToday = todayLessonActivity?.EnergySpent ?? 0;

                double effectiveDailyLimit = userSettings.DailyEnergy;

                if (lessonEnergySpentToday >= effectiveDailyLimit)
                    throw new QuotaFulfilledException("");

                double remainingEnergy = effectiveDailyLimit - lessonEnergySpentToday;
                sessionEnergy = Math.Min(remainingEnergy, FsrsConstants.MaxSessionEnergy);
            }

            await _unitOfWork.SaveChangesAsync(ct);

            var dedline = userLessonSettings.Deadline;

            var fromLangCode = lesson.TopicId == SystemTopicIds.Language ? AzureSpeechUtils.GetVoiceDetails(lesson.LanguageDirection?.FromLanguage).LanguageCode : null;
            var toLangCode = lesson.TopicId == SystemTopicIds.Language ? AzureSpeechUtils.GetVoiceDetails(lesson.LanguageDirection?.ToLanguage).LanguageCode : null;

            var cardWithProgress = await GetCardsWithProgressAsync(userId, lesson, lesson.Cards, dedline, fromLangCode, toLangCode, ct);

            if (cardWithProgress.All(x => x.Progress.NextRepetitionAt > now))
                throw new AllCardsStudiedException("");

            var repeatedCards = new List<CardWithProgressResponse>();
            var newCards = new List<CardWithProgressResponse>();

            var dueCards = cardWithProgress.Where(x => x.Progress.NextRepetitionAt <= now && x.Progress.Status != CardProgressStatusType.New).OrderBy(x => x.Progress.NextRepetitionAt);

            foreach (var card in dueCards)
            {
                if (sessionEnergy <= 0) break;
                repeatedCards.Add(card);
                sessionEnergy -= FsrsConstants.RepeatedCoefficient;
            }

            if (sessionEnergy > 0)
            {
                var availableNewCards = cardWithProgress
                    .Where(x => x.Progress.Status == CardProgressStatusType.New)
                    .ToArray();
                ArrayUtils.Shuffle(availableNewCards);

                foreach (var card in availableNewCards)
                {
                    if (sessionEnergy <= 0) break;
                    newCards.Add(card);
                    sessionEnergy -= FsrsConstants.NewCoefficient;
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
                TermAudioUrl = card.CustomTermAudioUrl
                    ?? (lesson.TopicId == SystemTopicIds.Language && fromLangCode != null
                        ? card.Term?.CollocationAudios?.FirstOrDefault(a => a.SpeechLanguageCode == fromLangCode)?.Url
                        : null),
                DefinitionAudioUrl = card.CustomDefinitionAudioUrl
                    ?? (lesson.TopicId == SystemTopicIds.Language && toLangCode != null
                        ? card.Definition?.CollocationAudios?.FirstOrDefault(a => a.SpeechLanguageCode == toLangCode)?.Url
                        : null),
                IsCustomTermAudio = !string.IsNullOrEmpty(card.CustomTermAudioUrl),
                IsCustomDefinitionAudio = !string.IsNullOrEmpty(card.CustomDefinitionAudioUrl),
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
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            return statistics
                .Select(stats =>
                {
                    var deadline = request.InteractedOnly ? stats.Card!.Lesson.UserLessonSettings.FirstOrDefault(s => s.UserId == userId)?.Deadline : null;

                    return new CardForSearchResponse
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

                        DeadlineProgressPercent = request.InteractedOnly
                            ? FsrsDeadlineHelper.CalculateProgressValue(stats.Stability, deadline, today)
                            : null,

                        Due = stats.Due,

                        LessonId = request.InteractedOnly ? stats.Card!.Lesson.PublicId : null,
                    };
                })
                .ToList();
        }

        public async Task UpdateCardsAudioAsync(long userId, Guid lessonId, List<UpdateCardsAudioDto> request, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicWithDetailsAsync(userId, lessonId, ct);

            if (lesson == null || lesson.User.Id != userId)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var cardsByIndex = lesson.Cards.ToDictionary(c => c.Index);
            var uploadRequests = new List<UploadAudioRequest<(Card Card, CardSideType Side)>>();

            foreach (var item in request)
            {
                if (!cardsByIndex.TryGetValue(item.Index, out var card))
                    continue;

                uploadRequests.Add(new UploadAudioRequest<(Card Card, CardSideType Side)>
                {
                    Key = (card, item.Side),
                    Name = $"{card.Id}-{item.Side}",
                    File = item.Stream
                });
            }

            if (!uploadRequests.Any())
                return;

            var uploadResponses = await _fileStorageService.UploadAudiosAsync(uploadRequests, UploadType.CardAudio, ct);

            foreach (var response in uploadResponses)
            {
                response.Key.Card.UpdateCustomAudio(response.Key.Side, response.Url);
            }

            await _unitOfWork.SaveChangesAsync(ct);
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
            return await ShortListResponseProcessAsync(userId, lessons, ct);
        }

        public async Task<List<LessonsShortListResponse>> GetLessonsShortListByUserIdAsync(long userId, GetUserShortListRequest request, CancellationToken ct)
        {
            var fromUser = await _userRepository.GetByPublicIdAsync(request.UserId, ct);

            if (fromUser == null)
                throw new EntityNotFoundException(DomainErrors.UserDoesNotExist);

            var lessons = await _lessonRepository.GetListByUserIdAsync(userId, fromUser.Id, request.Limit, request.SortType, ct);
            return await ShortListResponseProcessAsync(userId, lessons, ct);
        }

        public async Task<List<LessonsShortListResponse>> GetLessonsShortListByTitleAsync(long userId, SearchRequest searchRequest, CancellationToken ct)
        {
            var lessons = await _lessonRepository.GetListByTitleAsync(userId, searchRequest, ct);
            return await ShortListResponseProcessAsync(userId, lessons, ct);
        }

        public async Task<List<AddableLessonShortListResponse>> GetAddableLessonsShortListByTitleAsync(long userId, SearchAddableLessonRequest request, CancellationToken ct)
        {
            return await _lessonRepository.GetAddableListByTitle(userId, request, ct);
        }

        public async Task<List<LessonsShortListResponse>> GetLessonsShortListByIdsAsync(long userId, List<Guid> ids, CancellationToken ct)
        {
            var lessons = await _lessonRepository.GetListByIdsAsync(userId, ids, ct);

            var rawLessons = lessons
                .Where(x => _privacyService.HasAccess(userId, x))
                .Select(x =>
                {
                    var userSettings = x.UserLessonSettings.FirstOrDefault();
                    return new ShortLessonRawData
                    {
                        InternalId = x.Id,
                        Id = x.PublicId,
                        Title = x.Title,
                        ImageUrl = x.ImageUrl,
                        Topic = x.Topic.Name,
                        CardsCount = x.CardsCount,
                        UpdatedAt = x.UpdatedAt,
                        OpenedAt = userSettings?.OpenedAt,
                        IsHavePictures = x.IsHavePictures,
                        Deadline = x.UserLessonSettings.FirstOrDefault()?.Deadline
                    };
                })
                .ToList();

            return await ShortListResponseProcessAsync(userId, rawLessons, ct);
        }

        public async Task<List<LessonsShortListResponse>> GetDraftsShortListByUserIdAsync(long userId, int? limit, CancellationToken ct)
        {
            var lessonsDrafts = await _lessonRepository.GetDraftsListByUserIdAsync(userId, limit, ct);

            return lessonsDrafts.Select(x => new LessonsShortListResponse
            {
                Id = x.Id,
                Title = x.Title,
                UpdatedAt = x.CreatedAt,
                OpenedAt = x.CreatedAt,
                Topic = x.Topic,
                DeadlineDate = null
            }).ToList();
        }

        public async Task<List<LessonsShortListResponse>> GetFavoriteLessonsShortListByUserIdAsync(long userId, int? limit, CancellationToken ct)
        {
            var lessons = await _lessonRepository.GetFavoriteListAsync(userId, limit, ct);
            return await ShortListResponseProcessAsync(userId, lessons, ct);
        }

        public async Task<List<LessonsShortListResponse>> GetLatestLessonsShortListByUserIdAsync(long userId, int? limit, CancellationToken ct)
        {
            var lessons = await _lessonRepository.GetLatestListByUserIdAsync(userId, limit, ct);
            return await ShortListResponseProcessAsync(userId, lessons, ct);
        }

        public async Task<List<LessonsShortListResponse>> GetAllTimePopularLessonsShortListAsync(long userId, int? limit, CancellationToken ct)
        {
            var lessons = await _lessonRepository.GetPopularListAsync(userId, limit, ct);
            return await ShortListResponseProcessAsync(userId, lessons, ct);
        }

        public async Task<List<LessonsShortListResponse>> GetWeekPopularLessonsShortListAsync(long userId, int? limit, CancellationToken ct)
        {
            var lessons = await _lessonRepository.GetWeekPopularListAsync(userId, limit, ct);
            return await ShortListResponseProcessAsync(userId, lessons, ct);
        }

        private async Task<List<LessonsShortListResponse>> ShortListResponseProcessAsync(long userId, List<ShortLessonRawData> lessons, CancellationToken ct)
        {
            if (lessons == null || lessons.Count == 0)
                return new List<LessonsShortListResponse>();

            var fsrsStatsDict = await _lessonRepository.GetFsrsStatsForLessonsAsync(userId, lessons, ct);

            return lessons.Select(x =>
            {
                fsrsStatsDict.TryGetValue(x.InternalId, out var fsrs);

                return new LessonsShortListResponse
                {
                    Id = x.Id,
                    Title = x.Title,
                    ImageUrl = x.ImageUrl,
                    Topic = x.Topic,
                    CardsCount = x.CardsCount,
                    UpdatedAt = x.UpdatedAt,
                    OpenedAt = x.OpenedAt,
                    IsHavePictures = x.IsHavePictures,
                    FsrsDueCount = fsrs?.FsrsDueCount ?? 0,
                    FsrsNewCount = fsrs?.FsrsNewCount ?? x.CardsCount,
                    FsrsProgressPercent = fsrs?.FsrsProgressPercent ?? new FsrsProgressPercentDto(),
                    DeadlineProgressPercent = fsrs?.DeadlineProgressPercent,
                    DeadlineDate = x.Deadline
                };
            }).ToList();
        }

        #endregion

        #region UserLessonSettings
        public async Task UpdateUserLessonSettingsAsync(long userId, UpdateUserLessonSettingsRequest request, CancellationToken ct)
        {
            if (request.Deadline.HasValue)
            {
                var today = DateOnly.FromDateTime(DateTime.UtcNow);
                if (request.Deadline.Value <= today)
                    throw new EntityCreationException("Deadline must be in the future.");
            }

            var lesson = await _lessonRepository.GetByPublicIdAsyncWithUserSettings(request.LessonId, userId, ct);

            if (lesson == null)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var ignoreEnergy = request.IsEnergyIgnore ?? false;
            var existingSettings = lesson.UserLessonSettings.FirstOrDefault(s => s.UserId == userId);

            if (existingSettings == null)
            {
                if (!request.Deadline.HasValue && !ignoreEnergy)
                    return;

                var newSettings = new UserLessonSettings(userId, lesson.Id)
                {
                    Deadline = request.Deadline,
                    IsEnergyIgnored = ignoreEnergy
                };
                await _lessonRepository.AddUserLessonSettingsAsync(newSettings, ct);
            }
            else
            {
                existingSettings.Deadline = request.Deadline;
                if (request.IsEnergyIgnore.HasValue)
                    existingSettings.IsEnergyIgnored = request.IsEnergyIgnore.Value;
            }

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task UpdateFavoriteAsync(long userId, UpdateFavoriteRequest request, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicIdAsyncWithUserSettings(request.MaterialId, userId, ct);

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

        public async Task AddCurrentEnergyAsync(long userId, long lessonId, double quote, bool isNewCard, bool isFsrs, CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            var today = TimezoneUtils.GetUserLocalDate(DateTime.UtcNow, _timezoneContext.TimezoneId);

            var lesson = await _lessonRepository.GetByIdAsyncWithUserSettings(lessonId, userId, today, ct);
            if (lesson == null)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var (userSettings, dailyActivity) = await _userRepository.GetUserSettingsAndDailyActivityAsync(userId, today, ct);

            if (userSettings == null)
            {
                userSettings = new UserSettings(userId, FsrsConstants.DefaultDailyEnergy);
                await _userRepository.AddUserSettingsAsync(userSettings, ct);
            }
            else
            {
                userSettings.ResetDailyEnergyIfNeeded(today);
            }

            bool isNewFsrsSession = false;
            if (isFsrs)
            {
                isNewFsrsSession = userSettings.IsNewFsrsSession(now, TimeSpan.FromMinutes(3));
                userSettings.LastFsrsStudiedAt = now;
            }

            userSettings.CurrentEnergy += quote;
            await _eventPublisher.PublishAsync(new EnergyUpdateEvent(userId, userSettings.CurrentEnergy), ct);

            var lessonSettings = lesson.UserLessonSettings.FirstOrDefault();
            if (lessonSettings == null)
            {
                lessonSettings = new UserLessonSettings(userId, lesson.Id)
                {
                    LastStudiedAt = now
                };
                await _lessonRepository.AddUserLessonSettingsAsync(lessonSettings, ct);
            }
            else
            {
                lessonSettings.LastStudiedAt = now;
            }

            var lessonActivity = lesson.UserLessonActivities.FirstOrDefault();
            if (lessonActivity == null)
            {
                lessonActivity = new UserLessonActivity(userId, lesson.Id, today);
                lesson.UserLessonActivities.Add(lessonActivity);
            }

            if (isNewFsrsSession)
                lessonActivity.SessionCount++;

            lessonActivity.EnergySpent += quote;

            if (dailyActivity == null)
            {
                dailyActivity = new UserActivity(userId, today);
                await _userRepository.AddUserActivityAsync(dailyActivity, ct);
            }

            dailyActivity.EnergySpent += quote;
            if (isNewCard)
                dailyActivity.NewCardsCount++;
            else
                dailyActivity.ReviewedCardsCount++;

            var frozenActivities = StreakHelper.UpdateStreakAndFlame(userSettings, dailyActivity, today);
            if (frozenActivities.Count > 0)
            {
                await _userRepository.AddUserActivitiesAsync(frozenActivities, ct);
            }

            await _eventPublisher.PublishAsync(new StreakUpdatedEvent(userId, userSettings.CurrentStreak, dailyActivity.FlameStatus), ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task UpdateLessonScoresAsync(CancellationToken ct)
        {
            await _lessonRepository.UpdateAllScoresAsync(ct);
        }
        #endregion

        #region UserLessonAceess
        public async Task<PrivacySettingsResponse> GetPrivacySettingsAsync(long userId, Guid lessonId, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicIdWithAccessAsync(lessonId, ct);

            if (lesson == null || lesson.UserId != userId)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            if (lesson.Privacy == PrivacyType.ByPassword)
                return new PrivacySettingsResponse() { Password = lesson.Password };

            if (lesson.Privacy == PrivacyType.ByUsername)
            {
                if (lesson.UserLessonAccess.Any())
                {
                    var userIds = lesson.UserLessonAccess.Select(x => x.UserId).ToList();
                    var users = await _userRepository.GetByIdsAsync(userIds, ct);
                    var accessByUserId = lesson.UserLessonAccess.ToDictionary(x => x.UserId);

                    return new PrivacySettingsResponse()
                    {
                        UserAccess = users
                            .OrderByDescending(x => accessByUserId[x.Id].AddedAt)
                            .Select(x => new UsersAcessesResponse
                            {
                                UserId = x.PublicId.ToString(),
                                Name = x.Name,
                                Username = x.Username,
                                PictureUrl = x.PictureUrl,
                                AddedAt = accessByUserId[x.Id].AddedAt
                            })
                            .ToList()
                    };
                }
            }

            return new PrivacySettingsResponse();
        }

        public async Task AddUserAccessToLessonAsync(long userId, Guid lessonId, List<string> usernames, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicIdAsync(lessonId, ct);
            await AddUserAccessToLessonAsync(userId, lesson, usernames, ct);
        }

        private async Task AddUserAccessToLessonAsync(long userId, Lesson? lesson, List<string> usernames, CancellationToken ct)
        {
            if (lesson == null || lesson.UserId != userId)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var userIds = await _userRepository.GetIdsByUsernamesAsync(usernames, ct);
            var existingAccesses = await _privacyService.GetExistingAccessUserIdsAsync(lesson.Id, ct);
            var newUserIds = userIds.Except(existingAccesses).ToList();

            if (!newUserIds.Any()) return;

            var userLessonAccesses = newUserIds.Select(x => new UserLessonAccess(x, lesson)).ToList();

            await _privacyService.AddUsersAccessAsync(userLessonAccesses, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task DeleteUserAccessAsync(long userId, Guid lessonId, List<Guid> usernames, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicIdAsync(lessonId, ct);

            if (lesson == null || lesson.User.Id != userId)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            var userIds = await _userRepository.GetIdsByPublicIdsAsync(usernames, ct);
            var existingAccesses = await _privacyService.GetExistingAccessUserIdsAsync(lesson.Id, ct);
            var userIdsToDelete = userIds.Intersect(existingAccesses).ToList();

            if (!userIdsToDelete.Any()) return;

            var accessesToDelete = userIdsToDelete.Select(x => new UserLessonAccess(x, lesson.Id)).ToList();

            await _privacyService.DeleteUserAccessAsync(accessesToDelete, ct);
        }

        public async Task ClearAccess(long userId, Guid lessonId, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicIdAsync(lessonId, ct);
            await ClearAccess(userId, lesson, ct);
        }

        private async Task ClearAccess(long userId, Lesson lesson, CancellationToken ct)
        {
            if (lesson == null || lesson.User.Id != userId)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            await _privacyService.ClearAccessAsync(lesson.Id, ct);
        }

        public async Task UpdateAccessAsync(long userId, Guid lessonId, List<Guid> accessUsers, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicIdAsync(lessonId, ct);

            if (lesson == null || lesson.User.Id != userId)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            await UpdateAccessAsync(lesson, accessUsers, ct);
        }

        private async Task UpdateAccessAsync(Lesson lesson, List<Guid> accessUsers, CancellationToken ct)
        {
            var newUserIds = await _userRepository.GetIdsByPublicIdsAsync(accessUsers, ct);
            var oldUserIds = await _privacyService.GetExistingAccessUserIdsAsync(lesson.Id, ct);

            var addedUserIds = newUserIds.Where(x => !oldUserIds.Contains(x)).Select(x => new UserLessonAccess(x, lesson.Id)).ToList();
            var removedUserIds = oldUserIds.Where(x => !newUserIds.Contains(x)).Select(x => new UserLessonAccess(x, lesson.Id)).ToList();

            await _privacyService.AddUsersAccessAsync(addedUserIds, ct, false);
            await _privacyService.DeleteUserAccessAsync(removedUserIds, ct, false);

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task UpdatePasswordAsync(long userId, Guid lessonId, string password, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicIdAsync(lessonId, ct);

            if (lesson == null || lesson.User.Id != userId)
                throw new EntityNotFoundException(DomainErrors.LessonDoesNotExist);

            lesson.Password = password;
            await _unitOfWork.SaveChangesAsync(ct);
        }
        #endregion
    }
}

