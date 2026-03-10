using Common.DataTransferObjects;
using Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Persistence.Repositories;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Repositories
{
    public class SuggestionRepository : ISuggestionRepository
    {
        private readonly ITransactionManager _transactionManager;

        public SuggestionRepository(
            ITransactionManager transactionManager)
        {
            _transactionManager = transactionManager;
        }

        public async Task<Suggestion> CreateSuggestionAsync(
            string title,
            string summary,
            Guid userId)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var suggestionDataEntity = new SuggestionDataEntity
            {
                Title = title,
                Summary = summary,
                UserId = userId
            };

            await openResearchContext.Suggestions.AddAsync(suggestionDataEntity);
            await openResearchContext.SaveChangesAsync();

            return await GetById(suggestionDataEntity!.Id);
        }

        public async Task<Suggestion> GetSuggestionByIdAsync(Guid suggestionId)
        {
            var openResearchContext = await _transactionManager.GetContext();

            return await GetById(suggestionId);
        }

        public async Task<IEnumerable<Suggestion>> GetSuggestionsAsync(
            bool includeDeleted = false,
            string? searchText = null,
            Guid? userId = null
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var query = openResearchContext.Suggestions
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = $"%{searchText.ToLower()}%";

                query = query
                    .Where(x => EF.Functions.Like(x.Title.ToLower(), searchText) ||
                                EF.Functions.Like(x.Summary.ToLower(), searchText));
            }

            if (userId.HasValue)
            {
                query = query
                    .Where(x => x.UserId == userId.Value);
            }

            var suggestionIds = await query
                .Select(x => x.Id)
                .ToListAsync();

            var suggestions = await GetNonCyclicSuggestionsByIdsAsync(suggestionIds, includeDeleted);

            return suggestions.Select(x => x.ToCommonType());
        }

        public async Task<Suggestion> GetById(Guid suggestionId)
        {
            var suggestions = await GetNonCyclicSuggestionsByIdsAsync([suggestionId]);
            var suggestion = suggestions.FirstOrDefault();
            if (suggestion == null)
            {
                throw new NotFoundException($"{nameof(Suggestion)} with ID '{suggestionId}' does not exist");
            }

            return suggestion.ToCommonType();
        }

        public async Task CreateSuggestionTopicLinks(Guid suggestionId, IEnumerable<Guid> topicIds)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var existingTopics = await openResearchContext.SuggestionTopics
                .Where(st => st.SuggestionId == suggestionId)
                .ToListAsync();

            var newIds = topicIds.Except(existingTopics.Select(st => st.TopicId));
            var newRecords = newIds.Select(topicId => new SuggestionTopicDataEntity
            {
                TopicId = topicId,
                SuggestionId = suggestionId
            });

            await openResearchContext.SuggestionTopics.AddRangeAsync(newRecords);

            var deletedIds = existingTopics.Where(st => st.IsDeleted).Select(st => st.TopicId);
            var idsToRenew = topicIds.Intersect(deletedIds);

            var recordsToRenew = await openResearchContext.SuggestionTopics
                .Where(st => st.SuggestionId == suggestionId && idsToRenew.Contains(st.TopicId))
                .ToListAsync();

            openResearchContext.SuggestionTopics.UpdateRange(recordsToRenew);
            foreach (var record in recordsToRenew)
            {
                record.IsDeleted = false;
            }

            var activeIds = existingTopics.Where(st => !st.IsDeleted).Select(st => st.TopicId);
            var idsToRemove = activeIds.Except(topicIds);

            var recordsToRemove = await openResearchContext.SuggestionTopics
                .Where(st => st.SuggestionId == suggestionId && idsToRemove.Contains(st.TopicId))
                .ToListAsync();

            openResearchContext.SuggestionTopics.UpdateRange(recordsToRemove);
            foreach (var record in recordsToRemove)
            {
                record.IsDeleted = true;
            }

            await openResearchContext.SaveChangesAsync();
        }

        private async Task<IQueryable<SuggestionDataEntity>> GetNonCyclicSuggestionsByIdsAsync(IReadOnlyCollection<Guid> suggestionIds, bool includeDeleted = false)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var query = openResearchContext.Suggestions
                .Where(x => includeDeleted || !x.IsDeleted)
                .Include(x => x.User)
                .Include(x => x.SuggestionTopics)
                    .ThenInclude(st => st.Topic)
                    .ThenInclude(t => t.Discipline)
                .Where(x => !x.IsDeleted && suggestionIds.Contains(x.Id));

            var suggestions = await query.ToListAsync();

            foreach (var suggestion in suggestions)
            {
                suggestion.Topics = suggestion.SuggestionTopics
                    .Where(st => !st.IsDeleted)
                    .Select(st => st.Topic!)
                    .ToList();
            }

            return suggestions.AsQueryable();
        }
    }
}
