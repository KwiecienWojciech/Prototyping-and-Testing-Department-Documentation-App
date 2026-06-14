// Infrastructure/Persistence/Configurations/PrototypeRevisionConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

public class PrototypeRevisionConfiguration : IEntityTypeConfiguration<PrototypeRevision>
{
    public void Configure(EntityTypeBuilder<PrototypeRevision> builder)
    {
        builder.ToTable("PrototypeRevisions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
               .HasMaxLength(64); // dostosuj do swoich potrzeb

        builder.Property(x => x.CreatedAt)
               .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
               .HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(x => x.PrototypeOrder)
               .WithMany(p => p.PrototypeRevisions)
               .HasForeignKey(x => x.PrototypeOrderId)
               .OnDelete(DeleteBehavior.Cascade);

        // Jeśli chcesz unikalność nazwy rewizji w ramach prototypu:
        builder.HasIndex(x => new { x.PrototypeOrderId, x.Name }).IsUnique();
    }
}
