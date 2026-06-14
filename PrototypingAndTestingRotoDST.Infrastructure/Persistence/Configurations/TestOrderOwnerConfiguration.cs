using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Infrastructure.Persistence.Configurations
{
    public class TestOrderOwnerConfiguration : IEntityTypeConfiguration<TestOrderOwner>
    {
        public void Configure(EntityTypeBuilder<TestOrderOwner> builder)
        {
            builder.HasKey(to => new { to.TestOrderId, to.OwnerId });

            builder.HasOne(to => to.TestOrder)
                .WithMany(t => t.TestOrderOwners)
                .HasForeignKey(to => to.TestOrderId);

            builder.HasOne(to => to.Owner)
                .WithMany(o => o.TestOrderOwners)
                .HasForeignKey(to => to.OwnerId);
        }
    }
}
