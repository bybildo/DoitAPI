using Application.Interfaces.Internal;
using Application.Interfaces.Services;

namespace WebApi.BackgroundJobs
{
    public class AudioGenerationBackgroundService(ICollocationAudioQueue queue, IServiceScopeFactory scopeFactory, ILogger<AudioGenerationBackgroundService> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var job in queue.ReadAllAsync(stoppingToken))
            {
                try
                {
                    using var scope = scopeFactory.CreateScope();
                    var audioService = scope.ServiceProvider.GetRequiredService<IAudioService>();

                    await audioService.ProcessAudioJobAsync(job, stoppingToken);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error generating audio for collocations");
                }
            }
        }
    }
}
