using Application.DTOs.Audio;
using Application.Interfaces.Internal;
using System.Threading.Channels;

namespace WebApi.BackgroundJobs
{
    public class CollocationAudioQueue : ICollocationAudioQueue
    {
        private readonly Channel<CollocationAudioJob> _channel = Channel.CreateUnbounded<CollocationAudioJob>();

        public ValueTask EnqueueAsync(CollocationAudioJob job, CancellationToken ct = default) => _channel.Writer.WriteAsync(job, ct);
        public IAsyncEnumerable<CollocationAudioJob> ReadAllAsync(CancellationToken ct) => _channel.Reader.ReadAllAsync(ct);
    }
}
