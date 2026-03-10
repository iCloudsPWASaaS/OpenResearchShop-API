using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class SuggestionModel
    {
        public SuggestionModel(Suggestion suggestion)
        {
            Id = suggestion.Id;
            CreatedAt = suggestion.CreatedAt;
            Title = suggestion.Title;
            Summary = suggestion.Summary;

            User = new UserModel(suggestion.User);
            Topics = suggestion.Topics?.Select(x => new TopicModel(x));
            Organisation = suggestion.Organisation != null
                ? new OrganisationModel(suggestion.Organisation) 
                : null;
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public string Title { get; }

        public string Summary { get; }

        public UserModel User { get; }

        public OrganisationModel? Organisation { get; }
        public IEnumerable<TopicModel>? Topics { get; }
    }
}
