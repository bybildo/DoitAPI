using Application.Interfaces.Repositories;

namespace Infrastructure.Persistence.Repositories
{
    public class CollocationRepository : ICollocationRepository
    {
        public Task<Guid> GetIdAsync(string concept)
        {
            throw new NotImplementedException();
        }
    }
}
