namespace Application.Interfaces.Repositories
{
    public interface ICollocationRepository
    {
        Task<Guid> GetIdAsync(string concept);
    }
}
