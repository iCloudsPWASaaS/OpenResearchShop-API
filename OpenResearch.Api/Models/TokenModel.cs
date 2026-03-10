using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class TokenModel
    {
        public TokenModel(Token token)
        {
            Id = token.Id;
            CreatedAt = token.CreatedAt;
            TokenType = new TokenTypeModel(token.TokenType);
            User = token.User != null ? new UserModel(token.User) : null;
            Paper = token.Paper != null ? new PaperModel(token.Paper) : null;
            Project = token.Project != null ? new ProjectModel(token.Project) : null;
            Suggestion = token.Suggestion != null ? new SuggestionModel(token.Suggestion) : null;
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public TokenTypeModel TokenType { get; }

        public UserModel? User { get; }

        public PaperModel? Paper { get; }

        public ProjectModel? Project { get; }

        public SuggestionModel? Suggestion { get; }
    }
}
