using Common.DataTransferObjects;
using Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Persistence.Repositories;
using Persistence.Sql.EntityFramework;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Repositories
{
    public class OrganisationRepository : IOrganisationRepository
    {
        private readonly ITransactionManager _transactionManager;

        public OrganisationRepository(
            ITransactionManager transactionManager)
        {
            _transactionManager = transactionManager;
        }

        public async Task<Organisation> CreateOrganisationAsync(
            bool isPartnered,
            string name,
            string? description,
            string? website,
            Guid? organisationTypeId)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var organisationDataEntity = new OrganisationDataEntity
            {
                Name = name,
                Description = description,
                Website = website,
                IsPartnered = isPartnered,
                OrganisationTypeId = organisationTypeId
            };

            await openResearchContext.Organisations.AddAsync(organisationDataEntity);
            await openResearchContext.SaveChangesAsync();

            return await GetById(organisationDataEntity.Id);
        }

        public async Task<Organisation> GetOrganisationByIdAsync(Guid organisationId)
        {
            var organisations = await GetNonCyclicOrganisationsByIdsAsync(new[] { organisationId });

            if (!organisations.Any())
            {
                throw new NotFoundException($"{nameof(Organisation)} with ID '{organisationId}' not found");
            }

            return organisations.First().ToCommonType();
        }

        public async Task<IEnumerable<Organisation>> GetOrganisationsByIdsAsync(IReadOnlyCollection<Guid> organisationIds)
        {
            var organisations = await GetNonCyclicOrganisationsByIdsAsync(organisationIds);

            if (!organisations.Any())
            {
                throw new NotFoundException($"No {nameof(Organisation)}s found");
            }

            return organisations.Select(OrganisationDataEntity.Projection);
        }

        public async Task<IEnumerable<Organisation>> GetOrganisationsByUserIdAsync(Guid userId)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var organisationIds = await openResearchContext.UserOrganisations
                .Where(ou => ou.UserId == userId)
                .Select(ou => ou.OrganisationId)
                .ToListAsync();

            var organisations = await GetNonCyclicOrganisationsByIdsAsync(organisationIds);

            return organisations.Select(OrganisationDataEntity.Projection);
        }

        public async Task<IEnumerable<Organisation>> GetAllOrganisationsAsync()
        {
            var openResearchContext = await _transactionManager.GetContext();

            var organisations = await openResearchContext.Organisations
                .Where(x => !x.IsDeleted)
                .ToListAsync();

            return organisations.Select(OrganisationDataEntity.Projection.Compile().Invoke);
        }

        public async Task CreateUserOrganisationLinks(Guid userId, IEnumerable<Guid> organisationIds)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var existingOrganisations = await openResearchContext.UserOrganisations
                .Where(ou => ou.UserId == userId)
                .ToListAsync();

            var newIds = organisationIds.Except(existingOrganisations.Select(ou => ou.OrganisationId));
            var newRecords = newIds.Select(organisationId => new UserOrganisationDataEntity
            {
                OrganisationId = organisationId,
                UserId = userId
            });

            await openResearchContext.UserOrganisations.AddRangeAsync(newRecords);

            var deletedIds = existingOrganisations.Where(ou => ou.IsDeleted).Select(ou => ou.OrganisationId);
            var idsToRenew = organisationIds.Intersect(deletedIds);

            var recordsToRenew = await openResearchContext.UserOrganisations
                .Where(ou => ou.UserId == userId && idsToRenew.Contains(ou.OrganisationId))
                .ToListAsync();

            openResearchContext.UserOrganisations.UpdateRange(recordsToRenew);
            foreach (var record in recordsToRenew)
            {
                record.IsDeleted = false;
            }

            var activeIds = existingOrganisations.Where(ou => !ou.IsDeleted).Select(ou => ou.OrganisationId);
            var idsToRemove = activeIds.Except(organisationIds);

            var recordsToRemove = await openResearchContext.UserOrganisations
                .Where(ou => ou.UserId == userId && idsToRemove.Contains(ou.OrganisationId))
                .ToListAsync();

            openResearchContext.UserOrganisations.UpdateRange(recordsToRemove);
            foreach (var record in recordsToRemove)
            {
                record.IsDeleted = true;
            }

            await openResearchContext.SaveChangesAsync();
        }

        private async Task<Organisation> GetById(Guid organisationId)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var organisation = await openResearchContext.Organisations
                .Where(x => !x.IsDeleted)
                .SingleOrDefaultAsync(x => x.Id == organisationId);

            if (organisation == null)
            {
                throw new NotFoundException($"{nameof(Organisation)} with ID '{organisationId}' not found");
            }

            return organisation.ToCommonType();
        }

        private async Task<IQueryable<OrganisationDataEntity>> GetNonCyclicOrganisationsByIdsAsync(IReadOnlyCollection<Guid> organisationIds, bool getAll = false)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var organisations = await openResearchContext.Organisations
                .Where(x => !x.IsDeleted)
                .Include(o => o.UserOrganisations)
                .ThenInclude(ou => ou.User)
                .Where(x => getAll || organisationIds.Contains(x.Id))
                .ToListAsync();

            foreach (var organisation in organisations)
            {
                organisation.Users = organisation.UserOrganisations?.Select(ou => ou.User!).ToList();
            }

            return organisations.AsQueryable();
        }
    }
}
