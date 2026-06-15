namespace Application.Interfaces.Repositories
{
    public interface IConceptRepository
    {
        Task<Guid> GetIdAsync(string concept);
    }
}
