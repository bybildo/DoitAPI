using Application.Interfaces.Internal;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services
{
    public class CollectionPrivacyService : ICollectionPrivacyService
    {
        private readonly IUserCollectionAccessRepository _userCollectionAccessRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CollectionPrivacyService(IUserCollectionAccessRepository userCollectionAccessRepository, IUnitOfWork unitOfWork)
        {
            _userCollectionAccessRepository = userCollectionAccessRepository;
            _unitOfWork = unitOfWork;
        }

        public bool HasAccess(long userId, Collection collection)
        {
            if (collection.PrivacyType == PrivacyType.Public)
                return true;

            if (collection.UserId == userId)
                return true;

            if (collection.UserCollectionAccess?.Any(x => x.UserId == userId) == true)
                return true;

            return false;
        }

        public async Task<List<long>> GetExistingAccessUserIdsAsync(long lessonId, CancellationToken ct)
        {
            return await _userCollectionAccessRepository.GetExistingIdsAsync(lessonId, ct);
        }

        public async Task AddUsersAccessAsync(List<UserCollectionAccess> userCollectionAccesses, CancellationToken ct, bool saveChanges = true)
        {
            await _userCollectionAccessRepository.AddAsync(userCollectionAccesses, ct);
            if (saveChanges)
                await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task DeleteUserAccessAsync(List<UserCollectionAccess> userCollectionAccess, CancellationToken ct, bool saveChanges = true)
        {
            await _userCollectionAccessRepository.DeleteAsync(userCollectionAccess, ct);
            if (saveChanges)
                await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
