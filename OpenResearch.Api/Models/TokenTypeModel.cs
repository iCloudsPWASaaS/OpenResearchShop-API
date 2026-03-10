using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class TokenTypeModel
    {
        public TokenTypeModel(TokenType tokenType) 
        { 
            Id = tokenType.Id;
            CreatedAt = tokenType.CreatedAt;
            Name = tokenType.Name;
            Description = tokenType.Description;
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public string Name { get; set; }

        public string Description { get; set; }
    }
}
