using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class JournalEntryDataEntityConfiguration : DataEntityConfigurationBase<JournalEntryDataEntity>, IEntityTypeConfiguration<JournalEntryDataEntity>
    {
        public void Configure(EntityTypeBuilder<JournalEntryDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .Property(journalEntry => journalEntry.ActionType)
                .IsRequired();

            builder
                .Property(journalEntry => journalEntry.Description)
                .IsRequired();

            builder
                .Property(journalEntry => journalEntry.DebitAmount)
                .IsRequired();

            builder
                .Property(journalEntry => journalEntry.CreditAmount)
                .IsRequired();
        }
    }
}
