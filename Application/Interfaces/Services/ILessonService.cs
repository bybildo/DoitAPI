using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Services
{
    public interface ILessonService
    {
        Task<Guid> AddAsync(AddLessonRequest lessonRequest);
        Task<List<LessonsShortResponse>> GetLessonsShortListByUserIdAsync(Guid userId);
    }
}
