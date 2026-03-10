using Common.DataTransferObjects;

namespace Persistence.Repositories
{
    public interface ISuggestionRepository
    {
        public Task<Suggestion> CreateSuggestionAsync(string title, string summary, Guid userId);

        public Task<Suggestion> GetSuggestionByIdAsync(Guid suggestionId);

        public Task<IEnumerable<Suggestion>> GetSuggestionsAsync(
            bool includeDeleted = false,
            string? searchText = null,
            Guid? userId = null
        );

        public Task CreateSuggestionTopicLinks(Guid suggestionId, IEnumerable<Guid> topicIds);
    }
}
