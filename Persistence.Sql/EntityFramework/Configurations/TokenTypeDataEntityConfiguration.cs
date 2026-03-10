using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class TokenTypeDataEntityConfiguration : DataEntityConfigurationBase<TokenTypeDataEntity>, IEntityTypeConfiguration<TokenTypeDataEntity>
    {
        public void Configure(EntityTypeBuilder<TokenTypeDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .Property(tokenType => tokenType.Name)
                .IsRequired();

            builder
                .Property(tokenType => tokenType.Description)
                .IsRequired(false);
        }
    }
}
