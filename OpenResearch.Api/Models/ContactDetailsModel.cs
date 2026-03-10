using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class ContactDetailsModel
    {
        public ContactDetailsModel(ContactDetails contactDetails)
        {
            Id = contactDetails.Id;
            CreatedAt = contactDetails.CreatedAt;
            ContactType = contactDetails.ContactType;
            ContactDetail = contactDetails.ContactDetail;
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public string ContactType { get; }

        public string ContactDetail { get; }
    }
}
