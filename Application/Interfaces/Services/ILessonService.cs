using Application.DTOs.Cards.Responses;
using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;

namespace Application.Interfaces.Services
{
    public interface ILessonService
    {
        Task<Guid> AddAsync(Guid userId, AddLessonRequest lessonRequest, CancellationToken ct);
        Task<List<LessonsShortListResponse>> GetLessonsShortListByUserIdAsync(Guid userId, int? limit, CancellationToken ct);
        Task<LessonResponse> GetLessonByIdAsync(Guid userId, Guid lessonId, CancellationToken ct);
        Task<List<CardResponse>> GetCardsByLessonIdAsync(Guid userId, Guid lessonId, CancellationToken ct);
        Task AddLessonMemorizationAsync(Guid userId, UpdateLearningMemorizationRequest request, CancellationToken ct);
    }
}
