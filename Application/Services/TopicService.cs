using Application.DTOs.Search.Requests;
using Application.DTOs.Topics.Reqests;
using Application.DTOs.Topics.Request;
using Application.DTOs.Topics.Responses;
using Application.Interfaces.External;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Constants;
using Domain.Entities;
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
            string topicName = StringUtils.GetNormilizedTopic(request.Name);

            try
            {
                await _topicRepository.AddAsync(new Topic(topicName), ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (Exception)
            {
                throw new EntityAlreadyExistsException("Topic " + topicName + " already exists.");
            }
        }

        public async Task<Topic?> GetTopicByNameAsync(string name, CancellationToken ct)
        {
            return await _topicRepository.GetByNameAsync(name, ct);
        }

        public async Task<List<TopicResponse>?> GetTopicListByStringAsync(SearchTopicRequest request, CancellationToken ct)
        {
            var searchTags = await _topicRepository.GetListByTextAsync(request.Text, ct, request.Limit);
            return searchTags.Select(x => new TopicResponse() { Text = x.Name }).ToList();
        }

        public async Task<List<TopicSearchResponse>> GetTopicListByTextForSearchAsync(long userId, SearchRequest request, CancellationToken ct)
        {
            var searchTags = await _topicRepository.GetListByTextAsyncForSearch(userId, request, ct);
            return searchTags.Select(x => new TopicSearchResponse() { Id = x.Topic.Id, Text = x.Topic.Name, UsesTotal = x.UsesTotal }).ToList();
        }

        public async Task<List<string>> GetSupportedLanguageListAsync(CancellationToken ct)
        {
            return SupportedLanguages.GetSupportedCodes();
        }
    }
}
