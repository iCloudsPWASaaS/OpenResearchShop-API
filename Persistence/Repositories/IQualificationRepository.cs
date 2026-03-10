using Common.DataTransferObjects;

namespace Persistence.Repositories
{
    public interface IQualificationRepository
    {
        public Task<Qualification> CreateQualificationAsync(
            Guid userId,
            Guid organisationId,
            string title,
            string year);
    }
}
