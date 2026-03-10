using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class UserModel
    {
        public UserModel(User user)
        {
            Id = user.Id;
            CreatedAt = user.CreatedAt;
            RefreshToken = user.RefreshToken;
            Email = user.Email;
            FamilyName = user.FamilyName;
            GivenName = user.GivenName;
            Locale = user.Locale;
            PictureUrl = user.PictureUrl;
            PersonalStatement = user.PersonalStatement;
            ResearchContributions = user.ResearchContributions;
            SkillsAndExpertise = user.SkillsAndExpertise;
            WalletId = user.WalletId;
            Website = user.Website;

            Wallet = user.Wallet != null ? new WalletModel(user.Wallet) : null;
            ContactDetails = user.ContactDetails?.Select(x => new ContactDetailsModel(x));
            Experiences = user.Experiences?.Select(x => new ExperienceModel(x));
            Organisations = user.Organisations?.Select(x => new OrganisationModel(x));
            Qualifications = user.Qualifications?.Select(x => new QualificationModel(x));
            Topics = user.Topics?.Select(x => new TopicModel(x));
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public string? RefreshToken { get; }

        public string Email { get; }

        public string FamilyName { get; }

        public string GivenName { get; }

        public string? Locale { get; }

        public string? PictureUrl { get; }

        public string? PersonalStatement { get; }

        public string? ResearchContributions { get; }

        public string? SkillsAndExpertise { get; }

        public Guid WalletId { get; }
        
        public string? Website { get; }

        public WalletModel? Wallet { get; }

        public IEnumerable<ContactDetailsModel>? ContactDetails { get; }

        public IEnumerable<ExperienceModel>? Experiences { get; }

        public IEnumerable<NotificationModel>? Notifications { get; }

        public IEnumerable<OrganisationModel>? Organisations { get; }

        public IEnumerable<QualificationModel>? Qualifications { get; }

        public IEnumerable<TopicModel>? Topics { get; }
    }
}