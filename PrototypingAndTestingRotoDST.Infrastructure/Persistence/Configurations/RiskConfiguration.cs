using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

public class RiskConfiguration : IEntityTypeConfiguration<Risk>
{
    public void Configure(EntityTypeBuilder<Risk> builder)
    {
        builder.ToTable("Risks");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.RiskDescription)
            .IsRequired()
            .HasMaxLength(512); 

        builder.Property(r => r.CurrentRpn)
            .IsRequired(false);

        builder.Property(r => r.TargetRpn)
            .IsRequired(false);

        builder.HasOne(r => r.TestOrder)
            .WithMany(t => t.Risks)
            .HasForeignKey(r => r.TestOrderId)
            .OnDelete(DeleteBehavior.Cascade); 
    }
}
