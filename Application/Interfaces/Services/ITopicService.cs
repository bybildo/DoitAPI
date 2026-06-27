using Application.DTOs.Topics.Reqests;

namespace Application.Interfaces.Services
{
    public interface ITopicService
    {
        Task<int?> GetTopicIdAsync(string name);
        Task CreateTopicAsync(AddTopicRequest request);
    }
}
