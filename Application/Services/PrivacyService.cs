using Domain.Entities;
using Domain.Enums;
using Application.Interfaces.Services;
using Application.Interfaces.Repositories;
using Application.Interfaces.External;

namespace Application.Services
{
    public class PrivacyService : IPrivacyService
    {
        private readonly IUserLessonAccessRepository _userLessonAccessRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserRepository _userRepository;

        public PrivacyService(IUserLessonAccessRepository userLessonAccessRepository, IUnitOfWork unitOfWork, IUserRepository userRepository)
        {
            _userLessonAccessRepository = userLessonAccessRepository;
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
        }

        public bool HasAccess(long userId, Lesson lesson)
        {
            if (lesson.Privacy == PrivacyType.Public)
                return true;

            if (lesson.UserId == userId)
                return true;

            if (lesson.UserLessonAccess?.Any(x => x.UserId == userId) == true)
                return true;

            return false;
        }

        public async Task AddUserAccessAsync(UserLessonAccess userLessonAccess, CancellationToken ct, bool saveChanges = true)
        {
            await _userLessonAccessRepository.AddAsync(userLessonAccess, ct);
            if (saveChanges)
                await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task<List<long>> GetExistingAccessUserIdsAsync(long lessonId, CancellationToken ct)
        {
            return await _userLessonAccessRepository.GetExistingIdsAsync(lessonId, ct);
        }

        public async Task AddUsersAccessAsync(List<UserLessonAccess> userLessonAccesses, CancellationToken ct, bool saveChanges = true)
        {
            await _userLessonAccessRepository.AddAsync(userLessonAccesses, ct);
            if (saveChanges)
                await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task DeleteUserAccessAsync(List<UserLessonAccess> userLessonAccess, CancellationToken ct, bool saveChanges = true)
        {
            await _userLessonAccessRepository.DeleteAsync(userLessonAccess, ct);
            if (saveChanges)
                await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task ClearLessonAccessAsync(long lessonId, CancellationToken ct, bool saveChanges = true)
        {
            await _userLessonAccessRepository.DeleteAllByLessonIdAsync(lessonId, ct);
            if (saveChanges)
                await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
