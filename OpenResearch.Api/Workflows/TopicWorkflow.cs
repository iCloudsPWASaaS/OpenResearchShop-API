using Common.DataTransferObjects;
using Persistence.Repositories;

namespace OpenResearch.Api.Workflows
{
    public class TopicWorkflow
    {
        private readonly ITopicRepository _topicRepository;

        public TopicWorkflow(ITopicRepository topicRepository)
        {
            _topicRepository = topicRepository;
        }

        public Task<IEnumerable<Topic>> GetAllTopicsAsync()
        {
            return _topicRepository.GetAllTopicsAsync();
        }
    }
}
