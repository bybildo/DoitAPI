using Application.DTOs.Search.Requests;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(long id, CancellationToken ct);
        Task<User?> GetByPublicIdAsync(Guid publicUserId, CancellationToken ct);
        Task<int?> GetFirstAvailableUsernameSuffixAsync(string baseName, CancellationToken ct);
        Task<bool> IsUsernameTakenAsync(string username, CancellationToken ct);
        Task<List<User>> GetBySearchRequestAsync(long userId, SearchRequest request, CancellationToken ct);
    }
}
