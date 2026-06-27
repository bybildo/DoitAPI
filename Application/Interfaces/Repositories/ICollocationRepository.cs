namespace Application.Interfaces.Repositories
{
    public interface ICollocationRepository
    {
        Task<long> GetIdAsync(string concept);
    }
}
