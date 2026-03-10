using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("contact_details", Schema = "public")]
    public class ContactDetailsDataEntity : DataEntityBase
    {
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public UserDataEntity User { get; set; }

        public required string ContactType { get; set; }

        public required string ContactDetail { get; set; }

        public static Expression<Func<ContactDetailsDataEntity, ContactDetails>> Projection
        {
            get
            {
                return x => new ContactDetails(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.ContactType,
                    x.ContactDetail);
            }
        }

        public ContactDetails ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}