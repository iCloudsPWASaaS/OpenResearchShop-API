using Common.DataTransferObjects;

namespace Persistence.Repositories
{
    public interface ITopicRepository
    {
        Task<IEnumerable<Topic>> GetAllTopicsAsync();
        
        Task CreateUserTopicLinks(Guid userId, IEnumerable<Guid> topicIds);
        
        Task<IEnumerable<Guid>> GetUserIdsByTopicIdsAsync(IEnumerable<Guid> topicIds);
    }
}
