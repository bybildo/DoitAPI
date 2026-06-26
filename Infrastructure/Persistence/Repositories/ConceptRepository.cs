using Application.Interfaces.Repositories;

namespace Infrastructure.Persistence.Repositories
{
    public class ConceptRepository : IConceptRepository
    {
        public Task<Guid> getConceptIdAsync(string concept)
        {
            throw new NotImplementedException();
        }
    }
}
