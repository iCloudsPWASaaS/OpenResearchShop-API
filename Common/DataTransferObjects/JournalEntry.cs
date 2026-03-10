namespace Common.DataTransferObjects
{
    public class JournalEntry : ObjectBase
    {
        public JournalEntry(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            Guid userId,
            Guid walletId,
            string actionType,
            string description,
            decimal debitAmount,
            decimal creditAmount,
            Guid transactionKey
        )
            : base(id, createdAt, isDeleted)
        {
            UserId = userId;
            WalletId = walletId;
            ActionType = actionType;
            Description = description;
            DebitAmount = debitAmount;
            CreditAmount = creditAmount;
            TransactionKey = transactionKey;
        }

        public Guid UserId { get; }

        public Guid WalletId { get; }

        public string ActionType { get; }

        public string Description { get; }
     
        public decimal DebitAmount { get; }

        public decimal CreditAmount { get; }

        public Guid TransactionKey { get; }
    }
}
