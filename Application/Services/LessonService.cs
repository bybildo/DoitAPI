using Application.DTOs.Cards.Request;
using Application.DTOs.Cards.Responses;
using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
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
        IUserRepository _userRepository;
        IUnitOfWork _unitOfWork;
        ITagRepository _tagRepository;
        ILessonDraftRepository _lessonDraftRepository;
        IFileStorageService _fileStorageService;
        IAudioService _audioService;

        public LessonService(ILessonRepository lessonRepository, ICollocationService collocationService, ITopicService topicService, IUserRepository userRepository,
            ICardStatisticsRepository cardStatisticsRepository, IUnitOfWork unitOfWork, ITagRepository tagRepository, ILessonDraftRepository lessonDraftRepository,
            IFileStorageService fileStorageService, IAudioService audioService)
        {
            _lessonRepository = lessonRepository;
            _collocationService = collocationService;
            _topicService = topicService;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _cardStatisticsRepository = cardStatisticsRepository;
            _userRepository = userRepository;
            _tagRepository = tagRepository;
            _lessonDraftRepository = lessonDraftRepository;
            _fileStorageService = fileStorageService;
            _audioService = audioService;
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

            var cards = lessonRequest.Cards.Select(c =>
            {
                var term = !string.IsNullOrWhiteSpace(c.Term) ? collocationMap[c.Term] : null;
                var def = !string.IsNullOrWhiteSpace(c.Definition) ? collocationMap[c.Definition] : null;

                var card = new Card(term?.Id, def?.Id, c.TermImageUrl, c.DefinitionImageUrl)
                {
                    Term = term,
                    Definition = def
                };

                return card;
            }).ToList();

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
                IsHavePictures = isHasImage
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

            var cardsStatisticsDict = await _cardStatisticsRepository.GetDictionaryForCardsAsync(userId, lesson.Cards, ct);

            var memorizationType = lesson.UserLessonSettings.FirstOrDefault()?.MemorizationType ?? LearningMemorizationType.Standard;

            var cardsProgressDict = new Dictionary<long, int>(lesson.Cards.Count);
            foreach (var card in lesson.Cards)
                if (cardsStatisticsDict.TryGetValue(card.Id, out var stats))
                    cardsProgressDict.Add(card.Id, LearningMemorizationTypeHelper.CalculateProgressValue(stats.Stability, memorizationType));

            List<TeachingMethodsType> teachingMethods = new() { TeachingMethodsType.FlashCards, TeachingMethodsType.Choosing, TeachingMethodsType.Writing,
            TeachingMethodsType.AuditionChoosing, TeachingMethodsType.AuditionWriting, TeachingMethodsType.Matching, TeachingMethodsType.TrueOrFalse, TeachingMethodsType.Memory };

            List<string> tags = new();
            tags.AddRange(lesson.LessonTags.Select(x => x.Tag.Text).ToList());

            var fromLangCode = AzureSpeechUtils.GetVoiceDetails(lesson.LanguageDirection?.FromLanguage).LanguageCode;
            var toLangCode = AzureSpeechUtils.GetVoiceDetails(lesson.LanguageDirection?.ToLanguage).LanguageCode;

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
                Progress = lesson.Cards.Count > 0 ? cardsProgressDict.Values.Sum() / lesson.Cards.Count : 0,
                Tags = tags,
                MemorizationType = memorizationType,
                FromLanguage = lesson.LanguageDirection?.FromLanguage ?? string.Empty,
                ToLanguage = lesson.LanguageDirection?.ToLanguage ?? string.Empty,
                LessonImageUrl = lesson.ImageUrl,
                Cards = lesson.Cards.Select((c, index) => new CardWithProgressResponse()
                {
                    Index = index,
                    Card = new CardResponse()
                    {
                        Id = c.Id,
                        Term = c.Term?.Text,
                        Definition = c.Definition?.Text,
                        TermImageUrl = c.TermImageUrl,
                        DefinitionImageUrl = c.DefinitionImageUrl,
                        TermAudioUrl = lesson.TopicId == SystemTopicIds.Language ? c.Term?.CollocationAudios
                            .FirstOrDefault(a => a.SpeechLanguageCode == fromLangCode)?.Url : null,
                        DefinitionAudioUrl = lesson.TopicId == SystemTopicIds.Language ? c.Definition?.CollocationAudios
                            .FirstOrDefault(a => a.SpeechLanguageCode == toLangCode)?.Url : null,
                    },
                    Progress = cardsStatisticsDict.ContainsKey(c.Id) ? new()
                    {
                        Status = cardsStatisticsDict[c.Id].Status,
                        NextRepetitionAt = cardsStatisticsDict[c.Id].Due,
                        Stability = cardsStatisticsDict[c.Id].Stability,
                        Difficulty = cardsStatisticsDict[c.Id].Difficulty,
                        Percent = cardsProgressDict[c.Id]
                    } : new()
                }).ToArray(),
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

            var incomingPool = lessonRequest.Cards.Select(req => new
            {
                Request = req,
                NormTerm = StringUtils.GetNormilizedCollocation(req.Term),
                NormDef = StringUtils.GetNormilizedCollocation(req.Definition)
            }).ToList();

            var existingPool = lesson.Cards
                .Select(c => new
                {
                    DbCard = c,
                    NormTerm = c.Term != null ? StringUtils.GetNormilizedCollocation(c.Term.Text) : null,
                    NormDef = c.Definition != null ? StringUtils.GetNormilizedCollocation(c.Definition.Text) : null
                }).ToList();

            var unchangedCards = new List<(Card DbCard, CardRequest Request)>();
            var minorUpdatedCards = new List<(Card DbCard, CardRequest Request)>();
            var newOrDrasticCards = new List<CardRequest>();
            var deletedCards = new List<Card>();


            foreach (var incoming in incomingPool.ToList())
            {
                var exactMatch = existingPool.FirstOrDefault(e =>
                    e.NormTerm == incoming.NormTerm && e.NormDef == incoming.NormDef);

                if (exactMatch != null)
                {
                    unchangedCards.Add((exactMatch.DbCard, incoming.Request));
                    existingPool.Remove(exactMatch);
                    incomingPool.Remove(incoming);
                }
            }

            int maxAllowedTypos = 3;

            foreach (var incoming in incomingPool.ToList())
            {
                var bestMatch = existingPool
                    .Select(e => new
                    {
                        Existing = e,
                        TermDistance = StringUtils.GetLevenshteinDistance(incoming.NormTerm, e.NormTerm),
                        DefDistance = StringUtils.GetLevenshteinDistance(incoming.NormDef, e.NormDef)
                    })
                    .Select(m => new
                    {
                        m.Existing,
                        TotalTypos = m.TermDistance + m.DefDistance
                    })
                    .Where(m => m.TotalTypos <= maxAllowedTypos && m.TotalTypos > 0)
                    .OrderBy(m => m.TotalTypos)
                    .FirstOrDefault();

                if (bestMatch != null)
                {
                    minorUpdatedCards.Add((bestMatch.Existing.DbCard, incoming.Request));
                    existingPool.Remove(bestMatch.Existing);
                    incomingPool.Remove(incoming);
                }
            }

            newOrDrasticCards.AddRange(incomingPool.Select(i => i.Request));
            deletedCards.AddRange(existingPool.Select(e => e.DbCard));

            var textsToFetch = minorUpdatedCards.SelectMany(x => new[] { x.Request.Term, x.Request.Definition })
                .Concat(newOrDrasticCards.SelectMany(x => new[] { x.Term, x.Definition }))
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
            {
                await _unitOfWork.SaveChangesAsync(ct);
            }

            foreach (var card in deletedCards)
            {
                card.IsDeleted = true;
            }

            foreach (var (dbCard, request) in unchangedCards)
            {
                dbCard.UpdateDetails(dbCard.TermId, dbCard.DefinitionId, request.TermImageUrl, request.DefinitionImageUrl);
            }

            foreach (var (dbCard, request) in minorUpdatedCards)
            {
                var newTerm = !string.IsNullOrWhiteSpace(request.Term) ? collocationMap[request.Term] : null;
                var newDef = !string.IsNullOrWhiteSpace(request.Definition) ? collocationMap[request.Definition] : null;

                dbCard.UpdateDetails(newTerm?.Id, newDef?.Id, request.TermImageUrl, request.DefinitionImageUrl);
            }

            foreach (var request in newOrDrasticCards)
            {
                var term = !string.IsNullOrWhiteSpace(request.Term) ? collocationMap[request.Term] : null;
                var def = !string.IsNullOrWhiteSpace(request.Definition) ? collocationMap[request.Definition] : null;

                var newCard = new Card(term?.Id, def?.Id, request.TermImageUrl, request.DefinitionImageUrl)
                {
                    Term = term,
                    Definition = def,
                    Lesson = lesson
                };

                lesson.Cards.Add(newCard);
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

            lesson.IsHavePictures = lesson.Cards.Any(c =>
                !c.IsDeleted && (!string.IsNullOrWhiteSpace(c.TermImageUrl) || !string.IsNullOrWhiteSpace(c.DefinitionImageUrl)));

            if (topic.Id == SystemTopicIds.Language)
                await _audioService.UploadAudioToLessonCards(lesson, ct);

            await _unitOfWork.SaveChangesAsync(ct);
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
                .Where(c => !c.IsDeleted)
                .Select(c => new Card(
                    c.TermId,
                    c.DefinitionId,
                    c.TermImageUrl,
                    c.DefinitionImageUrl))
                .ToList();

            var newTags = sourceLesson.LessonTags
                .Select(t => new LessonTag(t.Tag))
                .ToList();

            var newLessonId = Guid.NewGuid();;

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
                IsHavePictures = sourceLesson.IsHavePictures
            };

            newCards.ForEach(c => c.Lesson = newLesson);
            newTags.ForEach(t => t.Lesson = newLesson);

            await _lessonRepository.AddAsync(newLesson, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return newLesson.PublicId;
        }
        #endregion

        #region Cards
        public async Task<List<CardResponse>> GetCardsByLessonIdAsync(long userId, Guid lessonId, CancellationToken ct)
        {
            var lesson = await _lessonRepository.GetByPublicIdAsyncWithCards(lessonId, ct, userId);

            if (lesson == null)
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
                })
               .ToList();

            await _unitOfWork.SaveChangesAsync(ct);
            return cards;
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
        public async Task<List<LessonsShortListResponse>> GetLessonsShortListByUserIdAsync(long userId, int? limit, CancellationToken ct)
        {
            var lessons = await _lessonRepository.GetListByUserIdAsync(userId, limit, ct);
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
            if (lessons.Count == 0)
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
                    OpenedAt = openedAt
                };
            }).ToList();

            return lessonsShortResponses;
        }

        #endregion

        #region UserLessonSettings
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

        public async Task UpdateLessonScoresAsync(CancellationToken ct)
        {
            await _lessonRepository.UpdateAllScoresAsync(ct);
        }
        #endregion
    }
}
