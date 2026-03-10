namespace Common.DataTransferObjects
{
    public class User : ObjectBase
    {
        public User(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            string? refreshToken,
            DateTime? refreshTokenExpiry,
            string email,
            string familyName,
            string givenName,
            string? locale,
            string? pictureUrl,
            string? personalStatement,
            string? researchContributions,
            string? skillsAndExpertise,
            Guid walletId,
            string? website,
            Wallet? wallet,
            IEnumerable<ContactDetails>? contactDetails,
            IEnumerable<Experience>? experiences,
            IEnumerable<Notification>? notifications,
            IEnumerable<Organisation>? organisations,
            IEnumerable<Project>? projects,
            IEnumerable<Proposal>? proposals,
            IEnumerable<Publication>? publications,
            IEnumerable<Qualification>? qualifications,
            IEnumerable<Suggestion>? suggestions,
            IEnumerable<Token>? tokens,
            IEnumerable<Topic>? topics
        )
            : base(id, createdAt, isDeleted)
        {
            RefreshToken = refreshToken;
            RefreshTokenExpiry = refreshTokenExpiry;
            Email = email;
            FamilyName = familyName;
            GivenName = givenName;
            Locale = locale;
            PictureUrl = pictureUrl;
            PersonalStatement = personalStatement;
            ResearchContributions = researchContributions;
            SkillsAndExpertise = skillsAndExpertise;
            WalletId = walletId;
            Website = website;

            Wallet = wallet;

            ContactDetails = contactDetails;
            Experiences = experiences;
            Notifications = notifications;
            Organisations = organisations;
            Projects = projects;
            Proposals = proposals;
            Publications = publications;
            Qualifications = qualifications;
            Suggestions = suggestions;
            Tokens = tokens;
            Topics = topics;
        }

        public string? RefreshToken { get; }

        public DateTime? RefreshTokenExpiry { get; }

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

        public Wallet? Wallet { get; }

        public IEnumerable<ContactDetails>? ContactDetails { get; }

        public IEnumerable<Experience>? Experiences { get; }

        public IEnumerable<Notification>? Notifications { get; }

        public IEnumerable<Organisation>? Organisations { get; }

        public IEnumerable<Project>? Projects { get; }

        public IEnumerable<Proposal>? Proposals { get; }

        public IEnumerable<Publication>? Publications { get; }

        public IEnumerable<Qualification>? Qualifications { get; }

        public IEnumerable<Suggestion>? Suggestions { get; }

        public IEnumerable<Token>? Tokens { get; }

        public IEnumerable<Topic>? Topics { get; }
    }
}