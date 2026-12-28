using Application.DTOs.Audio;
using Application.DTOs.External.FileStorage;
using Application.Interfaces.Internal;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services
{
    public class AzureCloudinaryAudioService : IAudioService
    {
        private readonly ISpeechService _speechService;
        private readonly ICollocationRepository _collocationRepository;
        private readonly IFileStorageService _fileStorageService;
        private readonly IUnitOfWork _unitOfWork;

        public AzureCloudinaryAudioService(ISpeechService speechService, ICollocationRepository collocationRepository, IFileStorageService fileStorageService, IUnitOfWork unitOfWork)
        {
            _speechService = speechService;
            _collocationRepository = collocationRepository;
            _fileStorageService = fileStorageService;
            _unitOfWork = unitOfWork;
        }

        public async Task ProcessAudioJobAsync(CollocationAudioJob job, CancellationToken ct)
        {
            var allIds = job.TermIds.Concat(job.DefinitionIds).Distinct().ToList();
            if (!allIds.Any()) return;

            var collocations = await _collocationRepository.GetByIdsWithAudiosAsync(allIds, ct);
            var map = collocations.ToDictionary(c => c.Id);

            var termCodes = AzureSpeechUtils.GetVoiceDetails(job.FromLanguage);
            var defCodes = AzureSpeechUtils.GetVoiceDetails(job.ToLanguage);

            var terms = new Dictionary<string, Collocation>();
            var definitions = new Dictionary<string, Collocation>();

            foreach (var id in job.TermIds)
            {
                if (map.TryGetValue(id, out var col) &&
                    !(col.CollocationAudios?.Any(a => a.SpeechLanguageCode == termCodes.LanguageCode) ?? false))
                {
                    terms.TryAdd(col.Text, col);
                }
            }

            foreach (var id in job.DefinitionIds)
            {
                if (map.TryGetValue(id, out var col) &&
                    !(col.CollocationAudios?.Any(a => a.SpeechLanguageCode == defCodes.LanguageCode) ?? false))
                {
                    definitions.TryAdd(col.Text, col);
                }
            }

            if (!terms.Any() && !definitions.Any()) return;

            var speechedText = terms.Any()
                ? await _speechService.GenerateAudioForWordsAsync(terms.Keys, termCodes.LanguageCode, termCodes.VoiceName, ct)
                : new Dictionary<string, byte[]>();

            var speechedDefinitions = definitions.Any()
                ? await _speechService.GenerateAudioForWordsAsync(definitions.Keys, defCodes.LanguageCode, defCodes.VoiceName, ct)
                : new Dictionary<string, byte[]>();

            var uploadRequests = new List<UploadAudioRequest<Collocation>>();
            var audioMeta = new Dictionary<string, (string Lang, string Voice, Collocation Col)>();

            foreach (var kvp in speechedText)
            {
                if (kvp.Value == null || kvp.Value.Length == 0)
                {
                    continue;
                }

                if (terms.TryGetValue(kvp.Key, out var collocation))
                {
                    string fileName = $"{collocation.Id}-{termCodes.LanguageCode}";

                    if (!audioMeta.ContainsKey(fileName))
                    {
                        uploadRequests.Add(new UploadAudioRequest<Collocation>
                        {
                            Key = collocation,
                            Name = fileName,
                            File = new MemoryStream(kvp.Value)
                        });

                        audioMeta[fileName] = (termCodes.LanguageCode, termCodes.VoiceName, collocation);
                    }
                }
            }

            foreach (var kvp in speechedDefinitions)
            {
                if (kvp.Value == null || kvp.Value.Length == 0)
                {
                    continue;
                }

                if (definitions.TryGetValue(kvp.Key, out var collocation))
                {
                    string fileName = $"{collocation.Id}-{defCodes.LanguageCode}";

                    if (!audioMeta.ContainsKey(fileName))
                    {
                        uploadRequests.Add(new UploadAudioRequest<Collocation>
                        {
                            Key = collocation,
                            Name = fileName,
                            File = new MemoryStream(kvp.Value)
                        });

                        audioMeta[fileName] = (defCodes.LanguageCode, defCodes.VoiceName, collocation);
                    }
                }
            }

            if (!uploadRequests.Any()) return;

            var uploadResponses = await _fileStorageService.UploadAudiosAsync(uploadRequests, UploadType.CollocationAudio, ct);

            foreach (var response in uploadResponses)
            {
                var meta = audioMeta[response.Name];
                meta.Col.CollocationAudios ??= new List<CollocationAudio>();
                meta.Col.CollocationAudios.Add(new CollocationAudio(
                    meta.Col.Id,
                    meta.Lang,
                    meta.Voice,
                    response.Url
                ));
            }

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
