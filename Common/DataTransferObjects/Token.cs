namespace Common.DataTransferObjects
{
    public class Token : ObjectBase
    {
        public Token(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            User? user,
            Token? parentToken,
            TokenType tokenType,
            Paper? paper,
            Project? project,
            Suggestion? suggestion
        )
            : base(id, createdAt, isDeleted)
        {
            User = user;
            ParentToken = parentToken;
            TokenType = tokenType;
            Paper = paper;
            Project = project;
            Suggestion = suggestion;
        }

        public User? User { get; }

        public Token? ParentToken { get; }

        public TokenType TokenType { get; }

        public Paper? Paper { get; }

        public Project? Project { get; }

        public Suggestion? Suggestion { get; }
    }
}
