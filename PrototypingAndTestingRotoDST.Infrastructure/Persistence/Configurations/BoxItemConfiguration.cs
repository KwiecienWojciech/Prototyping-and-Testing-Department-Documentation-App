using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrototypingAndTestingRotoDST.Domain.Entities.Warehouse;

namespace PrototypingAndTestingRotoDST.Infrastructure.Persistence.Configurations.Warehouse
{
    public class BoxItemConfiguration : IEntityTypeConfiguration<BoxItem>
    {
        public void Configure(EntityTypeBuilder<BoxItem> builder)
        {
            builder.HasKey(bi => new { bi.BoxId, bi.ItemId });

            builder.HasOne(bi => bi.Box)
                   .WithMany(b => b.BoxItems)
                   .HasForeignKey(bi => bi.BoxId);

            builder.HasOne(bi => bi.Item)
                   .WithMany(i => i.BoxItems)
                   .HasForeignKey(bi => bi.ItemId);
        }
    }
}
