namespace Common.DataTransferObjects
{
    public class ContactDetails : ObjectBase
    {
        public ContactDetails(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            string contactType,
            string contactDetail)
            : base(id, createdAt, isDeleted)
        {
            ContactType = contactType;
            ContactDetail = contactDetail;
        }

        public string ContactType { get; }

        public string ContactDetail { get; }
    }
}
