using DocumentFormat.OpenXml.Wordprocessing;

namespace Application.DTOs.Audio
{
    public record CollocationAudioJob(
        IReadOnlyCollection<long> TermIds,
        IReadOnlyCollection<long> DefinitionIds,
        string FromLanguage,
        string ToLanguage
    );
}
