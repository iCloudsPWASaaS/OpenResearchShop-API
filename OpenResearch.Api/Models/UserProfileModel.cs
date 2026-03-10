namespace OpenResearch.Api.Models
{
    public class UserProfileModel
    {
        public UserProfileModel(
            UserModel user,
            IEnumerable<ProjectModel>? projects,
            IEnumerable<ProposalModel>? proposals, 
            IEnumerable<PublicationModel>? publications, 
            IEnumerable<SuggestionModel>? suggestions)
        {
            User = user;
            Projects = projects;
            Proposals = proposals;
            Publications = publications;
            Suggestions = suggestions;
        }

        public UserModel User { get; }

        public IEnumerable<ProjectModel>? Projects { get; set; }

        public IEnumerable<ProposalModel>? Proposals { get; set; }

        public IEnumerable<PublicationModel>? Publications { get; set; }

        public IEnumerable<SuggestionModel>? Suggestions { get; set; }
    }
}
