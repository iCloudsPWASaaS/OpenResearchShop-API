using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class PaperModel
    {
        public PaperModel(Paper paper)
        {
            Id = paper.Id;
            CreatedAt = paper.CreatedAt;
            Title = paper.Title;
            Abstract = paper.Abstract;

            User = paper.User != null
                ? new UserModel(paper.User)
                : null;
            Medium = paper.Medium != null
                ? new MediumModel(paper.Medium)
                : null;
            Organisation = paper.Organisation != null
                ? new OrganisationModel(paper.Organisation)
                : null;
            Project = paper.Project != null
                ? new ProjectModel(paper.Project)
                : null;
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public string Abstract { get; }

        public string Title { get; }

        public UserModel? User { get; }

        public MediumModel? Medium { get; }

        public OrganisationModel? Organisation { get; }

        public ProjectModel? Project { get; }
    }
}
