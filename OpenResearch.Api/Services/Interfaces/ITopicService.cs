using OpenResearch.Api.Models;

namespace OpenResearch.Api.Services.Interfaces
{
    public interface ITopicService
    {
        Task<IEnumerable<TopicModel>> GetAllTopicsAsync();
    }
}