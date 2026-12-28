using Domain.Entities;
using Domain.Enums;
using Application.Interfaces.Services;
using Application.Interfaces.Repositories;
using Application.Interfaces.Internal;

namespace Application.Services
{
    public class LessonPrivacyService : ILessonPrivacyService
    {
        private readonly ICollectionPrivacyService _collectionPrivacyService;
        private readonly IUserLessonAccessRepository _userLessonAccessRepository;
        private readonly IUnitOfWork _unitOfWork;

        public LessonPrivacyService(IUserLessonAccessRepository userLessonAccessRepository,  IUnitOfWork unitOfWork, IUserRepository userRepository, ICollectionPrivacyService collectionPrivacyService )
        {
            _userLessonAccessRepository = userLessonAccessRepository;
            _unitOfWork = unitOfWork;
            _collectionPrivacyService = collectionPrivacyService;
        }

        public bool HasAccess(long userId, Lesson lesson)
        {
            if (lesson.Privacy == PrivacyType.Public)
                return true;

            if (lesson.UserId == userId)
                return true;

            if (lesson.UserLessonAccess?.Any(x => x.UserId == userId) == true)
                return true;

            foreach (var collection in lesson.CollectionLessons)
                if (collection.Collection.UserId == lesson.UserId &&
                    _collectionPrivacyService.HasAccess(userId, collection.Collection))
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

        public async Task ClearAccessAsync(long lessonId, CancellationToken ct, bool saveChanges = true)
        {
            await _userLessonAccessRepository.DeleteAllByLessonIdAsync(lessonId, ct);
            if (saveChanges)
                await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
