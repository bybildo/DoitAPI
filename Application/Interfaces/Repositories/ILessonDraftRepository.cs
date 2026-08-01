using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface ILessonDraftRepository
    {
        Task<LessonDraft?> GetByIdAsync(Guid lessonDraftId, CancellationToken ct);
        Task AddAsync(LessonDraft lessonDraft, CancellationToken ct);
        Task DeleteAsync(LessonDraft lessonDraft, CancellationToken ct);
    }
}
