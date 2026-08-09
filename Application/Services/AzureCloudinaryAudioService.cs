using Application.DTOs.External.FileStorage;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services
{
    public class AzureCloudinaryAudioService : IAudioService
    {
        private readonly ISpeechService _speechService;
        private readonly IFileStorageService _fileStorageService;

        public AzureCloudinaryAudioService(ISpeechService speechService, IFileStorageService fileStorageService)
        {
            _speechService = speechService;
            _fileStorageService = fileStorageService;
        }

        public async Task UploadAudioToLessonCards(Lesson lesson, CancellationToken ct)
        {
            if (lesson.TopicId != SystemTopicIds.Language) return;
            if (lesson.LanguageDirection == null) return;

            var termCodes = AzureSpeechUtils.GetVoiceDetails(lesson.LanguageDirection.FromLanguage);
            var definitionCodes = AzureSpeechUtils.GetVoiceDetails(lesson.LanguageDirection.ToLanguage);
            Dictionary<string, Collocation> terms = new();
            Dictionary<string, Collocation> definitions = new();

            foreach (var card in lesson.Cards)
            {
                if (card.Term != null)
                {
                    bool hasTermAudio = card.Term.CollocationAudios?.Any(
                        a => a.SpeechLanguageCode == termCodes.LanguageCode) ?? false;

                    if (!hasTermAudio) terms.TryAdd(card.Term.Text, card.Term);
                }

                if (card.Definition != null)
                {
                    bool hasDefAudio = card.Definition.CollocationAudios?.Any(
                        a => a.SpeechLanguageCode == definitionCodes.LanguageCode) ?? false;

                    if (!hasDefAudio) definitions.TryAdd(card.Definition.Text, card.Definition);
                }
            }

            var speechedText = await _speechService.GenerateAudioForWordsAsync(terms.Keys, termCodes.LanguageCode, termCodes.VoiceName, ct);
            var speechedDefinitions = await _speechService.GenerateAudioForWordsAsync(definitions.Keys, definitionCodes.LanguageCode, definitionCodes.VoiceName, ct);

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
                    string fileName = $"{collocation.Id}-{definitionCodes.LanguageCode}";

                    if (!audioMeta.ContainsKey(fileName))
                    {
                        uploadRequests.Add(new UploadAudioRequest<Collocation>
                        {
                            Key = collocation,
                            Name = fileName,
                            File = new MemoryStream(kvp.Value)
                        });

                        audioMeta[fileName] = (definitionCodes.LanguageCode, definitionCodes.VoiceName, collocation);
                    }
                }
            }

            if (!uploadRequests.Any()) return;

            var uploadResponses = await _fileStorageService.UploadAudiosAsync(uploadRequests, UploadType.CollocationAudio, ct);

            foreach (var response in uploadResponses)
            {
                var meta = audioMeta[response.Name]; 
                var collocation = meta.Col;  

                collocation.CollocationAudios ??= new List<CollocationAudio>();

                collocation.CollocationAudios.Add(new CollocationAudio(
                    collocation.Id,
                    meta.Lang,
                    meta.Voice,
                    response.Url
                ));
            }
        }
    }
}
