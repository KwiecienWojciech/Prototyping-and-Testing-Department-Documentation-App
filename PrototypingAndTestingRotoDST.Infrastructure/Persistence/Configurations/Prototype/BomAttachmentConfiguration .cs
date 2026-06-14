using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Infrastructure.Persistence.Configurations.Prototype
{
    public class BomAttachmentConfiguration : IEntityTypeConfiguration<BomAttachment>
    {
        public void Configure(EntityTypeBuilder<BomAttachment> b)
        {
            b.HasKey(x => x.Id);

            b.Property(x => x.FileName).IsRequired().HasMaxLength(255);
            b.Property(x => x.BlobUri).IsRequired().HasMaxLength(1024);
            b.Property(x => x.ContentType).IsRequired().HasMaxLength(128);
            b.Property(x => x.SizeBytes).IsRequired();
            b.Property(x => x.UploadedBy).IsRequired().HasMaxLength(256);
            b.Property(x => x.UploadedAt).IsRequired();

            // 1–1 PrototypeOrder <-> BomAttachment
            b.HasOne(x => x.PrototypeOrder)
             .WithOne(po => po.BomAttachment)
             .HasForeignKey<BomAttachment>(x => x.PrototypeOrderId)
             .OnDelete(DeleteBehavior.Cascade);

            // Ensure single BOM per prototype
            b.HasIndex(x => x.PrototypeOrderId).IsUnique();
        }
    }
}
