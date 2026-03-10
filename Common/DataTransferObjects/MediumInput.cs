namespace Common.DataTransferObjects
{
    public class MediumInput
    {
        public MediumInput(
            string fileName,
            string fileData,
            string mimeType,
            Guid userId,
            Guid? fundsRequestReviewId = null)
        {
            FileName = fileName;
            FileData = fileData;
            MimeType = mimeType;
            UserId = userId;
            FundsRequestReviewId = fundsRequestReviewId;
        }

        public string FileName { get; set; }

        public string FileData { get; set; }

        public string MimeType { get; set; }

        public Guid UserId { get; set; }

        public Guid? FundsRequestReviewId { get; set; }
    }
}
