using Common.DataTransferObjects;
using Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Persistence.Repositories;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Repositories
{
    public class TopicRepository: ITopicRepository
    {
        private readonly ITransactionManager _transactionManager;

        public TopicRepository(ITransactionManager transactionManager)
        {
            _transactionManager = transactionManager;
        }

        public async Task<IEnumerable<Topic>> GetAllTopicsAsync()
        {
            var openResearchContext = await _transactionManager.GetContext();

            return await openResearchContext.Topics
                .Where(x => !x.IsDeleted)
                .Include(x => x.Discipline)
                .Select(TopicDataEntity.Projection)
                .ToListAsync();
        }

        public async Task CreateUserTopicLinks(Guid userId, IEnumerable<Guid> topicIds)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var existingTopics = await openResearchContext.UserTopics
                .Where(ut => ut.UserId == userId)
                .ToListAsync();

            var newIds = topicIds.Except(existingTopics.Select(ut => ut.TopicId));
            var newRecords = newIds.Select(topicId => new UserTopicDataEntity
            {
                TopicId = topicId,
                UserId = userId
            });

            await openResearchContext.UserTopics.AddRangeAsync(newRecords);

            var deletedIds = existingTopics.Where(ut => ut.IsDeleted).Select(ut => ut.TopicId);
            var idsToRenew = topicIds.Intersect(deletedIds);

            var recordsToRenew = await openResearchContext.UserTopics
                .Where(ut => ut.UserId == userId && idsToRenew.Contains(ut.TopicId))
                .ToListAsync();

            openResearchContext.UserTopics.UpdateRange(recordsToRenew);
            foreach(var record in recordsToRenew)
            {
                record.IsDeleted = false;
            }

            var activeIds = existingTopics.Where(ut => !ut.IsDeleted).Select(ut => ut.TopicId);
            var idsToRemove = activeIds.Except(topicIds);

            var recordsToRemove = await openResearchContext.UserTopics
                .Where(ut => ut.UserId == userId && idsToRemove.Contains(ut.TopicId))
                .ToListAsync();

            openResearchContext.UserTopics.UpdateRange(recordsToRemove);
            foreach(var record in recordsToRemove)
            {
                record.IsDeleted = true;
            }

            await openResearchContext.SaveChangesAsync();
        }
        
        public async Task<IEnumerable<Guid>> GetUserIdsByTopicIdsAsync(IEnumerable<Guid> topicIds)
        {
            var openResearchContext = await _transactionManager.GetContext();

            return await openResearchContext.UserTopics
                .Where(x => !x.IsDeleted && topicIds.Contains(x.TopicId))
                .Select(x => x.UserId)
                .Distinct()
                .ToListAsync();
        }

        private async Task<Topic> GetById(Guid topicId)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var topic = await openResearchContext.Topics
                .Where(x => !x.IsDeleted)
                .SingleOrDefaultAsync(x => x.Id == topicId);

            if (topic == null)
            {
                throw new NotFoundException($"{nameof(Topic)} with ID '{topicId}' not found");
            }

            return topic.ToCommonType();
        }
    }
}
