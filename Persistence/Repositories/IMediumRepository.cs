using Common.DataTransferObjects;

namespace Persistence.Repositories
{
    public interface IMediumRepository
    {
        public Task<Medium> CreateMediumAsync(
            string fileName,
            string fileData,
            string mimeType,
            Guid userId,
            Guid? fundsRequestReviewId = null
        );

        public Task<bool> FileExists(int hashCode, Guid? fundsRequestId);
    }
}