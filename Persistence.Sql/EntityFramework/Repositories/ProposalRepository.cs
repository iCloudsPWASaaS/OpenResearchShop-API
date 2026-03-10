using System.Runtime.InteropServices;
using Common.DataTransferObjects;
using Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Persistence.Repositories;
using Persistence.Sql.EntityFramework.Entities;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Persistence.Sql.EntityFramework.Repositories
{
    public class ProposalRepository : IProposalRepository
    {
        private readonly ITransactionManager _transactionManager;

        public ProposalRepository(
            ITransactionManager transactionManager)
        {
            _transactionManager = transactionManager;
        }

        public async Task<Proposal> UpsertProposalAsync(
            Guid? proposalId,
            string title,
            string summary,
            string? introduction,
            string? literatureReview,
            string? aimsAndObjectives,
            string? researchDesignAndMethods,
            string? ethicalConsiderations,
            int? budget,
            Guid projectId,
            Guid? userId,
            Guid? walletId
        )
        {
            if (!proposalId.HasValue)
            {
                if (!userId.HasValue || !walletId.HasValue)
                {
                    throw new InvalidOperationException("User ID and wallet ID are required to create a new proposal");
                }

                return await CreateProposalAsync(
                    title,
                    summary,
                    introduction,
                    literatureReview,
                    aimsAndObjectives,
                    researchDesignAndMethods,
                    ethicalConsiderations,
                    budget,
                    projectId,
                    userId.Value,
                    walletId.Value
                );
            }

            return await UpdateProposalAsync(
                proposalId.Value,
                title,
                summary,
                introduction,
                literatureReview,
                aimsAndObjectives,
                researchDesignAndMethods,
                ethicalConsiderations
            );
        }

        public async Task<Proposal> GetProposalByIdAsync(Guid proposalId, bool includeWallet = false)
        {
            return await GetById(proposalId, includeWallet);
        }

        public async Task<Proposal> GetProposalByProjectIdAsync(Guid projectId)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var proposal = await openResearchContext.Proposals
                .FirstOrDefaultAsync(x => x.ProjectId == projectId);

            if (proposal == null)
            {
                throw new NotFoundException($"{nameof(Proposal)} with project ID '{projectId}' not found");
            }

            return await GetById(proposal.Id);
        }

        public async Task<IEnumerable<Proposal>> GetProposalsAsync(
            bool includeDeleted = false,
            string? searchText = null,
            Guid? projectId = null,
            Guid? userId = null
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var query = openResearchContext.Proposals
                .Include(x => x.Wallet)
                    .ThenInclude(x => x.JournalEntries)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = $"%{searchText.ToLower()}%";

                query = query
                    .Where(x => EF.Functions.Like(x.Title.ToLower(), searchText) ||
                                EF.Functions.Like(x.Summary.ToLower(), searchText) ||
                                (x.Introduction != null && EF.Functions.Like(x.Introduction.ToLower(), searchText)) ||
                                (x.AimsAndObjectives != null && EF.Functions.Like(x.AimsAndObjectives.ToLower(), searchText)));
            }

            if (projectId.HasValue)
            {
                query = query
                    .Where(x => x.ProjectId == projectId.Value);
            }

            if (userId.HasValue)
            {
                query = query
                    .Where(x => x.UserId == userId.Value);
            }

            var proposals = await query
                .Where(x => includeDeleted || !x.IsDeleted)
                .Select(ProposalDataEntity.Projection)
                .ToListAsync();

            return proposals;
        }

        private async Task<Proposal> CreateProposalAsync(
            string title,
            string summary,
            string? introduction,
            string? literatureReview,
            string? aimsAndObjectives,
            string? researchDesignAndMethods,
            string? ethicalConsiderations,
            int? budget,
            Guid projectId,
            Guid userId,
            Guid walletId
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var proposalDataEntity = new ProposalDataEntity
            {
                Title = title,
                Summary = summary,
                Introduction = introduction,
                LiteratureReview = literatureReview,
                AimsAndObjectives = aimsAndObjectives,
                DesignAndMethodology = researchDesignAndMethods,
                EthicalConsiderations = ethicalConsiderations,
                Budget = budget,
                ProjectId = projectId,
                UserId = userId,
                WalletId = walletId
            };

            await openResearchContext.Proposals.AddAsync(proposalDataEntity);
            await openResearchContext.SaveChangesAsync();

            return await GetById(proposalDataEntity.Id);
        }

        private async Task<Proposal> UpdateProposalAsync(
            Guid proposalId,
            string title,
            string summary,
            string? introduction,
            string? literatureReview,
            string? aimsAndObjectives,
            string? researchDesignAndMethods,
            string? ethicalConsiderations
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var proposalDataEntity = await openResearchContext
                .Proposals
                .FindAsync(proposalId);

            if (proposalDataEntity == null)
            {
                throw new DbUpdateException($"Proposal with ID '{proposalId}' does not exist");
            }

            openResearchContext.Proposals.Update(proposalDataEntity);

            proposalDataEntity.Title = title;
            proposalDataEntity.Summary = summary;
            proposalDataEntity.Introduction = introduction;
            proposalDataEntity.LiteratureReview = literatureReview;
            proposalDataEntity.AimsAndObjectives = aimsAndObjectives;
            proposalDataEntity.DesignAndMethodology = researchDesignAndMethods;
            proposalDataEntity.EthicalConsiderations = ethicalConsiderations;

            await openResearchContext.SaveChangesAsync();

            return await GetById(proposalId);
        }

        private async Task<Proposal> GetById(Guid proposalId, bool includeWallet = false)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var query = openResearchContext.Proposals
                .Where(x => !x.IsDeleted)
                .Include(x => x.User)
                .Include(x => x.Organisation)
                .Include(x => x.Project)
                    .ThenInclude(x => x.User)
                .Include(x => x.Wallet)
                    .ThenInclude(x => x.JournalEntries);

            if (includeWallet)
            {
                query = query
                    .Include(u => u.Wallet)
                        .ThenInclude(w => w.JournalEntries);
            }

            var proposal = await query
                .SingleOrDefaultAsync(x => x.Id == proposalId);

            if (proposal == null)
            {
                throw new NotFoundException($"{nameof(Proposal)} with ID '{proposalId}' not found");
            }

            return proposal.ToCommonType();
        }
    }
}
