using Application.DTOs.Topics.Reqests;

namespace Application.Interfaces.Services
{
    public interface ITopicService
    {
        Task<int?> GetTopicIdAsync(string name, CancellationToken ct);
        Task CreateTopicAsync(AddTopicRequest request, CancellationToken ct);
    }
}
