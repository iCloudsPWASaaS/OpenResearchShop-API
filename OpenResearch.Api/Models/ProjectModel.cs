using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class ProjectModel
    {
        public ProjectModel(Project project)
        {
            Id = project.Id;
            CreatedAt = project.CreatedAt;
            IsOpenAccess = project.IsOpenAccess;
            Title = project.Title;
            Summary = project.Summary;

            User = project.User != null
                ? new UserModel(project.User)
                : null;
            Organisation = project.Organisation != null
                ? new OrganisationModel(project.Organisation)
                : null;
            Topics = project.Topics != null
                ? project.Topics.Select(x => new TopicModel(x))
                : null;
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public bool IsOpenAccess { get; }

        public string Title { get; }

        public string? Summary { get; }

        public UserModel? User { get; }

        public OrganisationModel? Organisation { get; }
        
        public IEnumerable<TopicModel>? Topics { get; }
    }
}
