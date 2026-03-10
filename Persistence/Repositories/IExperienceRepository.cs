using Common.DataTransferObjects;

namespace Persistence.Repositories
{
    public interface IExperienceRepository
    {
        Task<Experience> CreateExperienceAsync(string position, DateTime startDate, DateTime? endTime, Guid organisationId,
            string? responsibilities, string? accomplishments, Guid userId);

        Task<Experience> GetExperienceByUserAndOrganisationAsync(Guid userId, Guid organisationId);
    }
}
