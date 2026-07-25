using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task AddAsync(User user, CancellationToken ct);
        Task<User?> GetByEmailAsync(string email, CancellationToken ct);
        Task<bool> IsExistByIdAsync(long userId, CancellationToken ct);
        Task<User?> GetByPublicIdAsync(Guid publicUserId, CancellationToken ct);
    }
}
