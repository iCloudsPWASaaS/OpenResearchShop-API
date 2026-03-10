using Common;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;

namespace OpenResearch.Api.Services.Interfaces
{
    public interface ISuggestionService
    {
        public Task<SuggestionModel> CreateSuggestionAsync(SuggestionInputModel suggestionModel, Guid userId);

        public Task<SuggestionModel> GetSuggestionByIdAsync(Guid suggestionId);

        public Task<PagedItems<SuggestionModel>> GetSuggestionsPagedAsync(int pageNumber, int pageSize, string? searchText = null, Guid? userId = null);
    }
}
