using Common;
using Common.DataTransferObjects;
using Common.Enums;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;
using OpenResearch.Api.Services.Interfaces;
using OpenResearch.Api.Workflows;

namespace OpenResearch.Api.Services
{
    public class SuggestionService : ISuggestionService
    {
        private readonly NotificationWorkflow _notificationWorkflow;
        private readonly SuggestionWorkflow _suggestionWorkflow;

        public SuggestionService(
            NotificationWorkflow notificationWorkflow,
            SuggestionWorkflow suggestionWorkflow
        )
        {
            _notificationWorkflow = notificationWorkflow ?? throw new ArgumentNullException(nameof(notificationWorkflow));
            _suggestionWorkflow = suggestionWorkflow ?? throw new ArgumentNullException(nameof(suggestionWorkflow));
        }

        public async Task<SuggestionModel> CreateSuggestionAsync(SuggestionInputModel suggestionModel, Guid userId)
        {
            var suggestion = await _suggestionWorkflow.CreateSuggestionAsync(suggestionModel, userId);
            if (suggestion == null)
            {
                throw new InvalidOperationException($"{nameof(Suggestion)} could not be created.");
            }

            await _notificationWorkflow.CreateTopicNotificationsAsync(
                EntityTypeEnum.SUGGESTION,
                suggestion.Id,
                suggestion.Title, 
                suggestionModel.TopicIds,
                userId
            );

            return new SuggestionModel(suggestion);
        }

        public async Task<SuggestionModel> GetSuggestionByIdAsync(Guid suggestionId)
        {
            var suggestion = await _suggestionWorkflow.GetSuggestionByIdAsync(suggestionId);
            return new SuggestionModel(suggestion);
        }

        public async Task<PagedItems<SuggestionModel>> GetSuggestionsPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchText = null,
            Guid? userId = null
        )
        {
            var suggestions = await _suggestionWorkflow.GetSuggestionsPagedAsync(pageNumber, pageSize, searchText, userId);
            return GetPagedModelItems(suggestions);
        }

        private PagedItems<SuggestionModel> GetPagedModelItems(PagedItems<Suggestion> pagedItems)
        {
            return new PagedItems<SuggestionModel>(
                pagedItems.Items.Select(x => new SuggestionModel(x)),
                pagedItems.PageNumber,
                pagedItems.PageSize,
                pagedItems.TotalItems);
        }
    }
}
