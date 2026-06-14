using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Infrastructure.Persistence.Configurations
{
    public class OwnerConfiguration : IEntityTypeConfiguration<Owner>
    {
        public void Configure(EntityTypeBuilder<Owner> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.FullName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(o => o.Email)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(o => o.UserId)
                .IsRequired();

            // Relacja wiele-do-wielu przez TestOrderOwner
            builder
                .HasMany(o => o.TestOrderOwners)
                .WithOne(to => to.Owner)
                .HasForeignKey(to => to.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
