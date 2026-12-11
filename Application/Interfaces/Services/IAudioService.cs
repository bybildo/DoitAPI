using Application.DTOs.Audio;
using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface IAudioService 
    {
        Task ProcessAudioJobAsync(CollocationAudioJob job, CancellationToken ct);
    }
}
