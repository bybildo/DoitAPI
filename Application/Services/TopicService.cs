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

        public async Task CreateTopicAsync(AddTopicRequest request)
        {
            var existingTopicId = await _topicRepository.GetIdAsync(request.Name);

            if (existingTopicId != null)
                throw new EntityAlreadyExistsException($"Topic with this name already exists.");

            await _topicRepository.AddAsync(request.Name);
        }

        public async Task<int?> GetTopicIdAsync(string name)
        {
            return await _topicRepository.GetIdAsync(name);
        }
    }
}
