using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class WalletDataEntityConfiguration : DataEntityConfigurationBase<WalletDataEntity>, IEntityTypeConfiguration<WalletDataEntity>
    {
        public void Configure(EntityTypeBuilder<WalletDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .HasMany(wallet => wallet.JournalEntries);
        }
    }
}
