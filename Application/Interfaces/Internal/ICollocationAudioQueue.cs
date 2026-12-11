using Application.DTOs.Audio;

namespace Application.Interfaces.Internal
{
    public interface ICollocationAudioQueue
    {
        ValueTask EnqueueAsync(CollocationAudioJob job, CancellationToken ct = default);
        IAsyncEnumerable<CollocationAudioJob> ReadAllAsync(CancellationToken ct);
    }
}
