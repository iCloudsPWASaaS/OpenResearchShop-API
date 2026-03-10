using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class MediumModel
    {
        public MediumModel(Medium medium)
        {
            Id = medium.Id;
            CreatedAt = medium.CreatedAt;
            FundsRequestReviewId = medium.FundsRequestReviewId;
            FileName = medium.FileName;
            FileData = medium.FileData;
            MimeType = medium.MimeType;
            User = medium.User;
        }
        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public Guid? FundsRequestReviewId { get; }

        public string FileName { get; set; }

        public string FileData { get; set; }

        public string MimeType { get; set; }

        public User? User { get; set; }

    }
}
