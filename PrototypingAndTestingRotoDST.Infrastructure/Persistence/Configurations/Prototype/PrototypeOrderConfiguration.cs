using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Infrastructure.Persistence.Configurations.Prototype
{
    public class PrototypeOrderConfiguration : IEntityTypeConfiguration<PrototypeOrder>
    {
        public void Configure(EntityTypeBuilder<PrototypeOrder> builder)
        {
            builder.HasKey(po => po.Id);

            builder.Property(t => t.ProductId)
                   .HasMaxLength(10);

            builder.Property(t => t.CreatorName)
                   .HasMaxLength(100);

            builder.Property(t => t.CreatorEmail)
                   .HasMaxLength(150);

            builder.Property(po => po.Name)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(po => po.OrderedBy)
                   .HasMaxLength(60);

            builder.Property(po => po.PrototypePurpose)
                   .HasMaxLength(1000);

            builder.Property(po => po.PrototypeDescription)
                   .HasMaxLength(1000);

            builder.Property(po => po.PrototypeType)
                   .HasConversion<int>(); // enum stored as int

            builder.HasMany(p => p.TestOrders)
                   .WithOne(t => t.PrototypeOrder)
                   .HasForeignKey(t => t.PrototypeOrderId)
                   .OnDelete(DeleteBehavior.SetNull);

            // NEW: one PrototypeOrder has many PrototypePhotos
            builder.HasMany(p => p.Photos)
                   .WithOne(p => p.PrototypeOrder)
                   .HasForeignKey(p => p.PrototypeOrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable("PrototypeOrders");
        }
    }
}
