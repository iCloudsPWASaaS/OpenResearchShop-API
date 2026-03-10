namespace Common.DataTransferObjects
{
    public class Medium : ObjectBase
    {
        public Medium(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            Guid? fundsRequestReviewId,
            string fileName,
            string fileData,
            string mimeType,
            User? user
        )
            : base(id, createdAt, isDeleted)
        {
            FundsRequestReviewId = fundsRequestReviewId;
            FileName = fileName;
            FileData = fileData;
            MimeType = mimeType;
            User = user;
        }

        public Guid? FundsRequestReviewId { get; set; }

        public string FileName { get; set; }

        public string FileData { get; set; }

        public string MimeType { get; set; }

        public User? User { get; set; }
    }
}
