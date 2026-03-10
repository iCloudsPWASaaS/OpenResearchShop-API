using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class DataEntityConfigurationBase<T>
        where T : DataEntityBase
    {
        public virtual void ConfigureBase(EntityTypeBuilder<T> builder)
        {
            builder
                .HasKey(x => x.Id);

            builder
                .Property(x => x.CreatedAt)
                .IsRequired();

            builder
                .Property(x => x.IsDeleted)
                .IsRequired();
        }
    }
}
