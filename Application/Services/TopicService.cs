using Application.DTOs.Topics.Reqests;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Exceptions;

namespace Application.Services
{
    public class TopicService : ITopicService
    {
        private readonly ITopicRepository _topicRepository;

        public TopicService(ITopicRepository topicRepository)
        {
            _topicRepository = topicRepository;
        }

        public async Task CreateTopicAsync(AddTopicRequest request, CancellationToken ct)
        {
            try
            {
                await _topicRepository.AddAsync(request.Name, ct);
            }
            catch (Exception)
            {
                throw new EntityAlreadyExistsException("Topic with this name already exists.");
            }
        }

        public async Task<int?> GetTopicIdAsync(string name, CancellationToken ct)
        {
            return await _topicRepository.GetIdAsync(name, ct);
        }
    }
}
