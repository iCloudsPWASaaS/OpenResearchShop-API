using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class TokenDataEntityConfiguration : DataEntityConfigurationBase<TokenDataEntity>, IEntityTypeConfiguration<TokenDataEntity>
    {
        public void Configure(EntityTypeBuilder<TokenDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .HasOne(token => token.User)
                .WithMany(user => user.Tokens)
                .IsRequired();

            builder
                .HasOne(token => token.ParentToken);

            builder
                .HasOne(token => token.TokenType);

            builder
                .HasOne(token => token.Paper);

            builder
                .HasOne(token => token.Project);

            builder
                .HasOne(token => token.Suggestion);
        }
    }
}
