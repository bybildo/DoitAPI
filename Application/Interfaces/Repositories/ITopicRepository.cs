namespace Application.Interfaces.Repositories
{
    public interface ITopicRepository
    {
        Task<int?> GetIdAsync(string text, CancellationToken ct);
        Task AddAsync(string text, CancellationToken ct);
    }
}
