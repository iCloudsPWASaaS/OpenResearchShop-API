using Common;
using Common.DataTransferObjects;
using Common.Exceptions;
using OpenResearch.Api.Models.Inputs;
using Persistence.Repositories;

namespace OpenResearch.Api.Workflows
{
    public class SuggestionWorkflow : WorkflowBase<Suggestion>
    {
        private readonly ISuggestionRepository _suggestionRepository;

        public SuggestionWorkflow(ISuggestionRepository suggestionRepository)
        {
            _suggestionRepository = suggestionRepository ?? throw new ArgumentNullException(nameof(suggestionRepository));
        }

        public async Task<Suggestion> CreateSuggestionAsync(SuggestionInputModel suggestionModel, Guid userId)
        {
            var newSuggestion = await _suggestionRepository.CreateSuggestionAsync(
                suggestionModel.Title, 
                suggestionModel.Summary, 
                userId);

            await _suggestionRepository.CreateSuggestionTopicLinks(newSuggestion.Id, suggestionModel.TopicIds);

            return newSuggestion;
        }

        public async Task<Suggestion> GetSuggestionByIdAsync(Guid suggestionId)
        {
            var suggestion = await _suggestionRepository.GetSuggestionByIdAsync(suggestionId);
            if (suggestion == null)
            {
                throw new NotFoundException($"{nameof(Suggestion)} with ID '{suggestionId}' not found.");
            }

            return suggestion;
        }

        public async Task<PagedItems<Suggestion>> GetSuggestionsPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchText = null,
            Guid? userId = null)
        {
            var suggestions = await _suggestionRepository.GetSuggestionsAsync(false, searchText, userId);
            return GetPagedItems(suggestions, pageNumber, pageSize);
        }
    }
}
