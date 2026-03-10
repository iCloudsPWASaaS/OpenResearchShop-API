using OpenResearch.Api.Models;
using OpenResearch.Api.Services.Interfaces;
using OpenResearch.Api.Workflows;

namespace OpenResearch.Api.Services
{
    public class TopicService : ITopicService
    {
        private readonly TopicWorkflow _topicWorkflow;

        public TopicService(TopicWorkflow topicWorkflow)
        {
            _topicWorkflow = topicWorkflow;
        }

        public async Task<IEnumerable<TopicModel>> GetAllTopicsAsync()
        {
            var topics = await _topicWorkflow.GetAllTopicsAsync();

            return topics.Select(t => new TopicModel(t));
        }
    }
}
