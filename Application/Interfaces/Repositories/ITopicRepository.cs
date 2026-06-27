namespace Application.Interfaces.Repositories
{
    public interface ITopicRepository
    {
        Task<int?> GetIdAsync(string text);
        Task AddAsync(string text);
    }
}
