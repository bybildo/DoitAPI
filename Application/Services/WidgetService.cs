using Application.DTOs.External.FileStorage;
using Application.DTOs.Widgets.Requests;
using Application.DTOs.Widgets.Responses;
using Application.Interfaces.External;
using Application.Interfaces.Internal;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Constants;
using Domain.Entities;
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
    }
}
