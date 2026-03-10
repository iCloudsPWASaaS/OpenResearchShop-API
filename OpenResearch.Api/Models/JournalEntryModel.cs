using System.Text.Json.Serialization;
using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class JournalEntryModel
    {
        public JournalEntryModel(JournalEntry journalEntry)
        {
            Id = journalEntry.Id;
            CreatedAt = journalEntry.CreatedAt;
            ActionType = journalEntry.ActionType;
            Description = journalEntry.Description ?? journalEntry.ActionType;
            DebitAmount = journalEntry.DebitAmount;
            CreditAmount = journalEntry.CreditAmount;
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public string ActionType { get; }

        public string Description { get; }

        public decimal DebitAmount { get; }

        public decimal CreditAmount { get; }
    }
}
