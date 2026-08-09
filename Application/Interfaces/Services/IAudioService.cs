using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface IAudioService 
    {
        Task UploadAudioToLessonCards(Lesson lesson, CancellationToken ct);
    }
}
