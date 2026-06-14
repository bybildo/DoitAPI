using Application.Interfaces.Repositories;

namespace Infrastructure.Repositories
{
    public class ConceptRepository : IConceptRepository
    {
        public Task<Guid> getConceptIdAsync(string concept)
        {
            throw new NotImplementedException();
        }
    }
}
