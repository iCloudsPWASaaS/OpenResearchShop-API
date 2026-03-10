using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("users", Schema = "public")]
    public class UserDataEntity : DataEntityBase
    {
        public Guid WalletId { get; set; }

        [ForeignKey(nameof(WalletId))]
        public WalletDataEntity? Wallet { get; set; }

        public string Email { get; set; }

        public string FamilyName { get; set; }

        public string GivenName { get; set; }

        public string? Locale { get; set; }

        public string? PictureUrl { get; set; }

        public string? PersonalStatement { get; set; }

        public string? ResearchContributions { get; set; }

        public string? SkillsAndExpertise { get; set; }

        public string? Website { get; set; }

        public string? RefreshToken { get; set; }

        public DateTime? RefreshTokenExpiry { get; set; }

        public ICollection<ContactDetailsDataEntity>? ContactDetails { get; set; }

        public ICollection<ExperienceDataEntity>? Experiences { get; set; }
        
        public ICollection<NotificationDataEntity>? Notifications { get; set; }

        public ICollection<ProjectDataEntity>? Projects { get; set; }
        
        public ICollection<ProposalDataEntity>? Proposals { get; set; }

        public ICollection<PublicationDataEntity>? Publications { get; set; }

        public ICollection<QualificationDataEntity>? Qualifications { get; set; }

        public ICollection<SuggestionDataEntity>? Suggestions { get; set; }
        
        public ICollection<TopicDataEntity>? Topics { get; set; }
        
        public ICollection<UserTopicDataEntity>? UserTopics { get; set; }
        
        public ICollection<OrganisationDataEntity>? Organisations { get; set; }

        public ICollection<TokenDataEntity>? Tokens { get; set; }

        public ICollection<UserOrganisationDataEntity>? UserOrganisations { get; set; }

        public static Expression<Func<UserDataEntity, User>> Projection
        {
            get
            {
                return x => new User(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.RefreshToken,
                    x.RefreshTokenExpiry,
                    x.Email,
                    x.FamilyName,
                    x.GivenName,
                    x.Locale,
                    x.PictureUrl,
                    x.PersonalStatement,
                    x.ResearchContributions,
                    x.SkillsAndExpertise,
                    x.WalletId,
                    x.Website,
                    x.Wallet != null
                        ? WalletDataEntity.Projection.Compile().Invoke(x.Wallet)
                        : null,
                    x.ContactDetails != null
                        ? x.ContactDetails.Select(ContactDetailsDataEntity.Projection.Compile().Invoke)
                        : null,
                    x.Experiences != null
                        ? x.Experiences.Select(ExperienceDataEntity.Projection.Compile().Invoke)
                        : null,
                    x.Notifications != null
                        ? x.Notifications.Select(NotificationDataEntity.Projection.Compile().Invoke)
                        : null,
                    x.Organisations != null
                        ? x.Organisations.Select(OrganisationDataEntity.Projection.Compile().Invoke)
                        : null,
                    x.Projects != null
                        ? x.Projects.Select(ProjectDataEntity.Projection.Compile().Invoke)
                        : null,
                    x.Proposals != null
                        ? x.Proposals.Select(ProposalDataEntity.Projection.Compile().Invoke)
                        : null,
                    x.Publications != null
                        ? x.Publications.Select(PublicationDataEntity.Projection.Compile().Invoke)
                        : null,
                    x.Qualifications != null
                        ? x.Qualifications.Select(QualificationDataEntity.Projection.Compile().Invoke)
                        : null,
                    x.Suggestions != null
                        ? x.Suggestions.Select( SuggestionDataEntity.Projection.Compile().Invoke)
                        : null,
                    x.Tokens != null
                        ? x.Tokens.Select(TokenDataEntity.Projection.Compile().Invoke)
                        : null,
                    x.Topics != null
                        ? x.Topics.Select(TopicDataEntity.Projection.Compile().Invoke)
                        : null
                );
            }
        }

        public User ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}