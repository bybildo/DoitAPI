using Application.DTOs.Topics.Reqests;
using Application.DTOs.Topics.Request;
using Application.DTOs.Topics.Responses;
using Application.Interfaces.External;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Constants;
using Domain.Exceptions;

namespace Application.Services
{
    public class TopicService : ITopicService
    {
        private readonly ITopicRepository _topicRepository;
        private readonly IUnitOfWork _unitOfWork;

        public TopicService(ITopicRepository topicRepository, IUnitOfWork unitOfWork)
        {
            _topicRepository = topicRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task CreateTopicAsync(AddTopicRequest request, CancellationToken ct)
        {
            try
            {
                await _topicRepository.AddAsync(request.Name, ct);
                await _unitOfWork.SaveChangesAsync(ct);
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

        public async Task<List<TopicResponse>?> GetTopicListByStringAsync(SearchTopicRequest request, CancellationToken ct)
        {
            var searchTags = await _topicRepository.GetListByTextAsync(request.Text, ct, request.Limit);
            return searchTags.Select(x => new TopicResponse() { Text = x.Name }).ToList();
        }

        public async Task<List<string>> GetSupportedLanguageListAsync(CancellationToken ct)
        {
            return SupportedLanguages.GetSupportedCodes();
        }
    }
}
