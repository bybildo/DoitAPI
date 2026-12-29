using Application.DTOs.External.FileStorage;
using Application.DTOs.Widgets.Requests;
using Application.DTOs.Widgets.Responses;
using Application.Interfaces.External;
using Application.Interfaces.Internal;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Constants;
using Domain.Entities.Witdgets;
using Domain.Enums;

namespace Application.Services
{
    public class WidgetService : IWidgetService
    {
        private readonly IWidgetRepository _widgetRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAiDailyWordGenerator _aiDailyWordGenerator;
        private readonly ISpeechService _speechService;
        private readonly IFileStorageService _fileStorageService;

        public WidgetService(
            IWidgetRepository widgetRepository,
            IUnitOfWork unitOfWork,
            IAiDailyWordGenerator aiDailyWordGenerator,
            ISpeechService speechService,
            IFileStorageService fileStorageService)
        {
            _widgetRepository = widgetRepository;
            _unitOfWork = unitOfWork;
            _aiDailyWordGenerator = aiDailyWordGenerator;
            _speechService = speechService;
            _fileStorageService = fileStorageService;
        }

        #region DailyWord

        public async Task<List<CreateDailyWordRequest>> GenerateDailyWordsBatchAsync(int count = 7, string targetLanguageCode = "en", CancellationToken ct = default)
        {
            var existingWords = await _widgetRepository.GetExistingTargetWordsAsync(ct);

            var generatedDtos = await _aiDailyWordGenerator.GenerateDailyWordsAsync(
                count,
                SupportedLanguages.GetSupportedCodes(),
                existingWords,
                ct);

            if (generatedDtos.Count == 0)
                return generatedDtos;

            var (speechLanguageCode, speechVoiceName) = AzureSpeechUtils.GetVoiceDetails(targetLanguageCode);

            var wordsToSynthesize = generatedDtos.Select(x => x.TargetWord).Distinct();
            var audioBytesMap = await _speechService.GenerateAudioForWordsAsync(
                wordsToSynthesize,
                speechLanguageCode,
                speechVoiceName,
                ct);

            var uploadRequests = new List<UploadAudioRequest<string>>();
            var streamsToDispose = new List<MemoryStream>();

            try
            {
                foreach (var dto in generatedDtos)
                {
                    if (!audioBytesMap.TryGetValue(dto.TargetWord, out var bytes) || bytes.Length == 0)
                        continue;

                    var stream = new MemoryStream(bytes);
                    streamsToDispose.Add(stream);

                    var safeFileName = $"{dto.TargetWord.Trim().ToLowerInvariant().Replace(' ', '_')}_{Guid.NewGuid():N}";

                    uploadRequests.Add(new UploadAudioRequest<string>
                    {
                        Key = dto.TargetWord,
                        Name = safeFileName,
                        File = stream
                    });
                }

                if (uploadRequests.Count > 0)
                {
                    var uploadResults = await _fileStorageService.UploadAudiosAsync(uploadRequests, UploadType.DailyWordAudio, ct);

                    var urlByWord = uploadResults.ToDictionary(r => r.Key, r => r.Url, StringComparer.OrdinalIgnoreCase);

                    foreach (var dto in generatedDtos)
                    {
                        if (urlByWord.TryGetValue(dto.TargetWord, out var audioUrl))
                        {
                            dto.AudioUrl = audioUrl;
                        }
                    }
                }
            }
            finally
            {
                foreach (var stream in streamsToDispose)
                {
                    await stream.DisposeAsync();
                }
            }

            return generatedDtos;
        }

        public async Task<int> AddDailyWordAsync(CreateDailyWordRequest dto, CancellationToken ct = default)
        {
            var entity = MapToEntity(dto);

            await _widgetRepository.AddDailyWordAsync(entity, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return entity.Id;
        }

        public async Task AddDailyWordsRangeAsync(IEnumerable<CreateDailyWordRequest> dtos, CancellationToken ct = default)
        {
            var entities = dtos.Select(MapToEntity).ToList();

            if (entities.Count == 0)
                return;

            await _widgetRepository.AddDailyWordsRangeAsync(entities, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task<DailyWordResponse?> GetDailyWordAsync(string languageCode = "uk", DateOnly? date = null, CancellationToken ct = default)
        {
            var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);

            var dailyWord = await _widgetRepository.GetDailyWordByDateAsync(targetDate, ct);

            if (dailyWord == null)
            {
                var unassignedWord = await _widgetRepository.GetUnassignedDailyWordAsync(ct);

                if (unassignedWord != null)
                {
                    unassignedWord.Date = targetDate;

                    try
                    {
                        await _unitOfWork.SaveChangesAsync(ct);
                        dailyWord = unassignedWord;
                    }
                    catch
                    {
                        dailyWord = await _widgetRepository.GetDailyWordByDateAsync(targetDate, ct);
                    }
                }
            }

            dailyWord ??= await _widgetRepository.GetRandomDailyWordAsync(ct);

            if (dailyWord == null)
                return null;

            return MapToResponse(dailyWord, languageCode);
        }

        private static DailyWord MapToEntity(CreateDailyWordRequest dto)
        {
            return new DailyWord
            {
                Date = dto.Date,
                TargetWord = dto.TargetWord.Trim(),
                PartOfSpeech = dto.PartOfSpeech,
                Transcription = dto.Transcription?.Trim(),
                Example = dto.Example.Trim(),
                AudioUrl = dto.AudioUrl,
                Translations = dto.Translations,
                CreatedAt = DateTime.UtcNow
            };
        }

        private static DailyWordResponse MapToResponse(DailyWord entity, string languageCode)
        {
            if (!entity.Translations.TryGetValue(languageCode, out var localized) && !entity.Translations.TryGetValue("en", out localized))
            {
                localized = entity.Translations.Values.FirstOrDefault();
            }

            return new DailyWordResponse
            {
                TargetWord = entity.TargetWord,
                PartOfSpeech = entity.PartOfSpeech,
                Transcription = entity.Transcription,
                Example = entity.Example,
                AudioUrl = entity.AudioUrl,
                Translation = localized?.Translation ?? string.Empty,
                ExampleTranslation = string.IsNullOrWhiteSpace(localized?.ExampleTranslation) ? null : localized.ExampleTranslation
            };
        }
        #endregion

        #region DailyPolls
        public async Task AddDailyPollAsync(CreateDailyPollRequest request, CancellationToken ct)
        {
            var entity = MapToEntity(request);
            await _widgetRepository.AddDailyPollAsync(entity, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task AddDailyPollsRangeAsync(IEnumerable<CreateDailyPollRequest> requests, CancellationToken ct)
        {
            var entities = requests.Select(MapToEntity).ToList();
            if (entities.Count == 0)
                return;

            await _widgetRepository.AddDailyPollsRangeAsync(entities, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task<DailyPollResponse?> GetDailyPollAsync(long? userId, string languageCode, DateOnly? date, CancellationToken ct)
        {
            var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
            var poll = await ResolveDailyPollForDateAsync(targetDate, ct);

            if (poll == null)
                return null;

            int? selectedOptionOrder = userId.HasValue ? await _widgetRepository.GetUserVoteOptionOrderAsync(poll.Id, userId.Value, ct) : null;

            return MapToResponse(poll, languageCode, selectedOptionOrder);
        }

        public async Task<DailyPollResponse> VoteDailyPollAsync(long userId, int optionOrder, string languageCode, CancellationToken ct)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var poll = await ResolveDailyPollForDateAsync(today, ct) ?? 
                throw new KeyNotFoundException("Today's daily poll was not found.");

            if (poll.Date != today)
            {
                throw new InvalidOperationException("Voting is only allowed for today's poll.");
            }

            var targetOption = poll.Options.FirstOrDefault(o => o.Order == optionOrder)
                ?? throw new ArgumentException($"Option with order {optionOrder} does not exist in today's poll.");

            var existingOptionOrder = await _widgetRepository.GetUserVoteOptionOrderAsync(poll.Id, userId, ct);
            if (existingOptionOrder.HasValue)
            {
                throw new InvalidOperationException("You have already voted in today's poll and cannot change your choice.");
            }

            var vote = new DailyPollVote
            {
                DailyPollId = poll.Id,
                UserId = userId,
                DailyPollOptionId = targetOption.Id,
                VotedAt = DateTime.UtcNow
            };

            await _widgetRepository.AddDailyPollVoteAsync(vote, ct);

            try
            {
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (Exception)
            {
                throw new InvalidOperationException("You have already voted in today's poll and cannot change your choice.");
            }

            await _widgetRepository.IncrementOptionVotesAsync(targetOption.Id, ct);
            targetOption.VotesCount += 1;

            return MapToResponse(poll, languageCode, selectedOptionOrder: optionOrder);
        }

        private async Task<DailyPoll?> ResolveDailyPollForDateAsync(DateOnly targetDate, CancellationToken ct)
        {
            var poll = await _widgetRepository.GetDailyPollByDateAsync(targetDate, ct);
            if (poll != null)
                return poll;

            var unassignedPoll = await _widgetRepository.GetUnassignedDailyPollAsync(ct);
            if (unassignedPoll != null)
            {
                unassignedPoll.Date = targetDate;

                try
                {
                    await _unitOfWork.SaveChangesAsync(ct);
                    return unassignedPoll;
                }
                catch (Exception)
                {
                    _widgetRepository.Detach(unassignedPoll);
                    return await _widgetRepository.GetDailyPollByDateAsync(targetDate, ct);
                }
            }

            var randomPoll = await _widgetRepository.GetRandomDailyPollAsync(ct);
            if (randomPoll == null)
                return null;

            var clonedPoll = new DailyPoll
            {
                Date = targetDate,
                Question = randomPoll.Question,
                QuestionTranslations = new Dictionary<string, string>(randomPoll.QuestionTranslations),
                Options = randomPoll.Options.Select(o => new DailyPollOption
                {
                    Order = o.Order,
                    Text = o.Text,
                    ImageUrl = o.ImageUrl,
                    VotesCount = 0,
                    TextTranslations = new Dictionary<string, string>(o.TextTranslations)
                }).ToList()
            };

            await _widgetRepository.AddDailyPollAsync(clonedPoll, ct);

            try
            {
                await _unitOfWork.SaveChangesAsync(ct);
                return clonedPoll;
            }
            catch (Exception)
            {
                _widgetRepository.Detach(clonedPoll);
                return await _widgetRepository.GetDailyPollByDateAsync(targetDate, ct);
            }
        }

        private static DailyPoll MapToEntity(CreateDailyPollRequest request)
        {
            return new DailyPoll
            {
                Date = request.Date,
                Question = request.Question.Trim(),
                QuestionTranslations = request.QuestionTranslations ?? new(),
                Options = request.Options
                    .Select((opt, index) => new DailyPollOption
                    {
                        Order = (byte)(opt.Order > 0 ? opt.Order : index + 1),
                        Text = opt.Text.Trim(),
                        ImageUrl = string.IsNullOrWhiteSpace(opt.ImageUrl) ? null : opt.ImageUrl.Trim(),
                        TextTranslations = opt.TextTranslations ?? new()
                    })
                    .ToList()
            };
        }

        private static DailyPollResponse MapToResponse(DailyPoll poll, string languageCode, int? selectedOptionOrder)
        {
            var localizedQuestion = poll.QuestionTranslations.TryGetValue(languageCode, out var qTrans) && !string.IsNullOrWhiteSpace(qTrans)
                    ? qTrans
                    : poll.Question;

            var hasVoted = selectedOptionOrder.HasValue;
            var orderedOptions = poll.Options.OrderBy(o => o.Order).ToList();
            var totalVotes = hasVoted ? orderedOptions.Sum(o => o.VotesCount) : 0;

            var optionResponses = orderedOptions.Select(opt =>
            {
                var localizedText =
                    opt.TextTranslations.TryGetValue(languageCode, out var oTrans) && !string.IsNullOrWhiteSpace(oTrans)
                        ? oTrans
                        : opt.Text;

                double? percentage = hasVoted
                    ? (totalVotes > 0 ? Math.Round((double)opt.VotesCount / totalVotes * 100, 1) : 0)
                    : null;

                return new DailyPollOptionResponse
                {
                    Order = opt.Order,
                    Text = localizedText,
                    ImageUrl = opt.ImageUrl,
                    Percentage = percentage
                };
            }).ToList();

            return new DailyPollResponse
            {
                Question = localizedQuestion,
                SelectedOptionOrder = selectedOptionOrder,
                Options = optionResponses
            };
        }
        #endregion
    }
}
