namespace Application.Interfaces.Repositories
{
    public interface IConceptRepository
    {
        Task<Guid> getConceptIdAsync(string concept);
    }
}
