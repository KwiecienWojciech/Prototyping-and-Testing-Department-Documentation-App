using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Domain.Enums;

public class TestOrderConfiguration : IEntityTypeConfiguration<TestOrder>
{
    public void Configure(EntityTypeBuilder<TestOrder> builder)
    {
        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.Description)
            .HasMaxLength(1000);

        builder.Property(t => t.CreatorName)
            .HasMaxLength(100);

        builder.Property(t => t.CreatorEmail)
            .HasMaxLength(150);

        builder.Property(t => t.Priority)
            .HasConversion<int?>()
            .HasDefaultValue(Priority.Low);

        builder.Property(t => t.TestOrderStatus)
            .HasConversion<int?>()
            .HasDefaultValue(TestOrderStatus.Waiting);

        builder.Property(t => t.EstimatedEndDate);

        builder.HasOne(t => t.Project)
            .WithMany(p => p.TestOrders)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(t => t.Observations)
            .WithOne(o => o.TestOrder)
            .HasForeignKey(o => o.TestOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.Report)   
            .WithOne(r => r.TestOrder)
            .HasForeignKey<TestOrderReport>(r => r.TestOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(t => t.Risks)
            .WithOne(r => r.TestOrder)
            .HasForeignKey(r => r.TestOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(t => t.TestOrderOwners)
            .WithOne(to => to.TestOrder)
            .HasForeignKey(to => to.TestOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(t => t.TestingLearningCards)
            .WithOne(c => c.TestOrder)
            .HasForeignKey(c => c.TestOrderId)
            .OnDelete(DeleteBehavior.Cascade); // lub inne zachowanie, zależnie od logiki

        builder.HasOne(t => t.PrototypeOrder)
            .WithMany(p => p.TestOrders)
            .HasForeignKey(t => t.PrototypeOrderId)
            .OnDelete(DeleteBehavior.SetNull); // keep TestOrder when prototype is deleted

        builder.HasIndex(t => t.PrototypeOrderId);
    }
}
