using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class LessonDraftRepository : ILessonDraftRepository
    {
        private readonly AppDbContext _dbContext;

        public LessonDraftRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(LessonDraft lessonDraft, CancellationToken ct)
        {
            _dbContext.LessonDrafts.Add(lessonDraft);
        }

        public async Task<LessonDraft?> GetByIdAsync(Guid lessonDraftId, CancellationToken ct)
        {
            return await _dbContext.LessonDrafts.FirstOrDefaultAsync(x => x.Id == lessonDraftId);
        }

        public async Task DeleteAsync(LessonDraft lessonDraft, CancellationToken ct)
        {
            _dbContext.LessonDrafts.Remove(lessonDraft);
        }
    }
}
