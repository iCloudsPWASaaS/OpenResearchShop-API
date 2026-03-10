using Common.Enums;

namespace OpenResearch.Api.Models.Inputs
{
    public class TokenInputModel
    {
        public Guid OwnerUserId { get; set; }

        public TokenTypeEnum TokenType { get; set; }

        public Guid? ParentTokenId { get; set; }

        public Guid? PaperId { get; set; }

        public Guid? ProjectId { get; set; }

        public Guid? SuggestionId { get; set; }

        public static TokenInputModel CreatePaperTokenInputModel(
            Guid ownerUserId,
            TokenTypeEnum tokenTypeId,
            Guid paperId,
            Guid? parentTokenId = null
        )
        {
            return new TokenInputModel
            {
                OwnerUserId = ownerUserId,
                TokenType = tokenTypeId,
                ParentTokenId = parentTokenId,
                PaperId = paperId
            };
        }

        public static TokenInputModel CreateProjectTokenInputModel(
            Guid ownerUserId,
            TokenTypeEnum tokenType,
            Guid? projectId,
            Guid? parentTokenId = null
        )
        {
            return new TokenInputModel
            {
                OwnerUserId = ownerUserId,
                TokenType = tokenType,
                ParentTokenId = parentTokenId,
                ProjectId = projectId
            };
        }

        public static TokenInputModel CreateIpTokenInputModel(
            Guid ownerUserId,
            TokenTypeEnum tokenType,
            Guid projectId,
            Guid? parentTokenId = null
        )
        {
            return new TokenInputModel
            {
                OwnerUserId = ownerUserId,
                TokenType = tokenType,
                ParentTokenId = parentTokenId,
                ProjectId = projectId
            };
        }

        public static TokenInputModel CreateSuggestionTokenInputModel(
            Guid ownerUserId,
            TokenTypeEnum tokenType,
            Guid suggestionId,
            Guid? parentTokenId = null
        )
        {
            return new TokenInputModel
            {
                OwnerUserId = ownerUserId,
                TokenType = tokenType,
                ParentTokenId = parentTokenId,
                SuggestionId = suggestionId
            };
        }
    }
}
