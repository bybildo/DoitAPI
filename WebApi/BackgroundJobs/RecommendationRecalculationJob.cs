using Application.Interfaces.Services;

namespace WebApi.BackgroundJobs
{
    public class RecommendationRecalculationJob : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public RecommendationRecalculationJob(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var lessonService = scope.ServiceProvider.GetRequiredService<ILessonService>();
                    await lessonService.UpdateLessonScoresAsync(stoppingToken);
                }

                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
        }
    }
}
