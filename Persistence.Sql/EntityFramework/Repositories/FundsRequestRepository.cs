using Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Persistence.Sql.EntityFramework.Entities;
using Persistence.Repositories;
using Common.DataTransferObjects;
using Common.Enums;

namespace Persistence.Sql.EntityFramework.Repositories
{
    public class FundsRequestRepository : IFundsRequestRepository
    {
        private readonly ITransactionManager _transactionManager;

        public FundsRequestRepository(
            ITransactionManager transactionManager)
        {
            _transactionManager = transactionManager;
        }

        public async Task<FundsRequest> CreateFundsRequestAsync(
            decimal amountRequested,
            string reason,
            Guid proposalId,
            Guid userId)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var fundsRequestDataEntity = new FundsRequestDataEntity
            {
                AmountRequested = amountRequested,
                Reason = reason,
                Status = FundsRequestStatusEnum.PENDING,
                ProposalId = proposalId,
                UserId = userId
            };

            await openResearchContext.FundsRequests.AddAsync(fundsRequestDataEntity);
            await openResearchContext.SaveChangesAsync();

            return await GetById(fundsRequestDataEntity.Id);
        }

        public async Task<FundsRequest> GetFundsRequestByIdAsync(Guid fundsRequestId)
        {
            return await GetById(fundsRequestId);
        }

        public async Task<IEnumerable<FundsRequest>> GetFundsRequestsAsync(
            bool includeDeleted = false,
            Guid? proposalId = null,
            Guid? userId = null
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var query = openResearchContext.FundsRequests
                .Where(x => includeDeleted || !x.IsDeleted);

            if (proposalId.HasValue)
            {
                query = query
                    .Where(x => x.ProposalId == proposalId);
            }

            if (userId.HasValue)
            {
                query = query
                    .Where(x => x.UserId == userId.Value);
            }

            var fundsRequestIds = await query
                .Select(x => x.Id)
                .ToListAsync();

            var fundsRequests = await GetByIdsAsync(fundsRequestIds);

            return fundsRequests.Select(x => x.ToCommonType());
        }

        public async Task<FundsRequest> UpdateFundsRequestAsync(
            Guid fundsRequestId,
            decimal amountRequested,
            string reason)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var fundsRequestDataEntity = await openResearchContext
                .FundsRequests
                .FindAsync(fundsRequestId);

            if (fundsRequestDataEntity == null)
            {
                throw new DbUpdateException($"{nameof(FundsRequest)} with ID '{fundsRequestId}' does not exist");
            }

            fundsRequestDataEntity.AmountRequested = amountRequested;
            fundsRequestDataEntity.Reason = reason;

            await openResearchContext.SaveChangesAsync();

            return await GetById(fundsRequestId);
        }

        public async Task<FundsRequest> SetFundsRequestComplete(Guid fundsRequestId)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var fundsRequestDataEntity = await openResearchContext.FundsRequests
                .FindAsync(fundsRequestId);

            if (fundsRequestDataEntity == null)
            {
                throw new DbUpdateException($"{nameof(FundsRequest)} with ID '{fundsRequestId}' does not exist");
            }

            // Given the path we've taken to get here, it's likely that we
            // need to remove the change tracking on the record so that
            // additional changes can be made.
            // The original changes will not be overwritten or lost as we
            // call SaveChangesAsync after each update.

            openResearchContext.ChangeTracker.Clear();

            openResearchContext.Update(fundsRequestDataEntity);

            fundsRequestDataEntity.Status = FundsRequestStatusEnum.COMPLETE;

            await openResearchContext.SaveChangesAsync();

            return await GetById(fundsRequestId);
        }

        private async Task<FundsRequest> GetById(Guid fundsRequestId)
        {
            var fundsRequests = await GetByIdsAsync([fundsRequestId]);
            var fundsRequest = fundsRequests.FirstOrDefault();
            if (fundsRequest == null)
            {
                throw new NotFoundException($"{nameof(FundsRequest)} with ID '{fundsRequestId}' does not exist");
            }

            return fundsRequest.ToCommonType();
        }

        private async Task<IQueryable<FundsRequestDataEntity>> GetByIdsAsync(IReadOnlyCollection<Guid> fundsRequestIds, bool includeDeleted = false)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var query = openResearchContext.FundsRequests
                .Where(x => includeDeleted || !x.IsDeleted)
                .Where(x => fundsRequestIds.Contains(x.Id))
                .Include(x => x.Proposal)
                    .ThenInclude(x => x.Wallet)
                    .ThenInclude(x => x.JournalEntries)
                .Include(x => x.Review)
                    .ThenInclude(x => x.Media)
                .Include(x => x.Review)
                    .ThenInclude(x => x.Requirements)
                .Include(x => x.User);

            var fundsRequests = await query.ToListAsync();

            return fundsRequests.AsQueryable();
        }
    }
}
