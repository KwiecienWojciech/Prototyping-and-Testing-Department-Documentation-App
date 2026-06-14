using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrototypingAndTestingRotoDST.Domain.Entities;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Infrastructure.Persistence.Configurations.Prototype
{
    public class PrototypePhotoConfiguration : IEntityTypeConfiguration<PrototypePhoto>
    {
        public void Configure(EntityTypeBuilder<PrototypePhoto> builder)
        {
            builder.HasKey(pp => pp.Id);

            builder.Property(pp => pp.FileName)
                   .IsRequired()
                   .HasMaxLength(255);

            builder.Property(pp => pp.BlobUri)
                   .IsRequired()
                   .HasMaxLength(2048);

            builder.Property(pp => pp.ContentType)
                   .IsRequired()
                   .HasMaxLength(128);

            builder.Property(pp => pp.UploadedAtUtc)
                   .IsRequired();

            builder.Property(pp => pp.SizeBytes)
                   .IsRequired();

            // Relacja z PrototypeOrder
            builder.HasOne(pp => pp.PrototypeOrder)
                   .WithMany(po => po.Photos)
                   .HasForeignKey(pp => pp.PrototypeOrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable("PrototypePhotos");
        }
    }
}
