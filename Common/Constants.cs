namespace Common
{
    public static class Constants
    {
        public static readonly Guid ServiceMasterUserId = Guid.Parse("00000000-0000-0000-0000-000000000000");

        public const string MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

        #region NotificationStrings
        public const string NewProjectNotification = "{0} has created a project '{1}' which is linked to your interests.";
        public const string NewSuggestionNotification = "{0} has suggested '{1}' which is linked to your interests.";
        #endregion NotificationStrings

        #region TransactionTypes

        public const string JournalEntryDeposit = "Deposit";
        public const string JournalEntryFundProposal = "Funded Proposal";
        public const string JournalEntryReceivedFunding = "Received Funding";
        public const string JournalEntryWithdrawal = "Withdrawal";

        private const string JournalEntryDepositDescription = "User added {0} to their wallet";
        private const string JournalEntryFundProposalDescription = "Funded proposal '{0}' for {1}";
        private const string JournalEntryReceivedFundingDescription = "Received {0} funding from proposal '{1}'";
        private const string JournalEntryWithdrawalDescription = "Withdrew {0}";

        public static Dictionary<string, string> ActionTypeFormatStrings = new Dictionary<string, string>
        {
            { JournalEntryDeposit, JournalEntryDepositDescription },
            { JournalEntryFundProposal, JournalEntryFundProposalDescription },
            { JournalEntryReceivedFunding, JournalEntryReceivedFundingDescription },
            { JournalEntryWithdrawal, JournalEntryWithdrawalDescription }
        };

        #endregion TransactionTypes
    }
}
