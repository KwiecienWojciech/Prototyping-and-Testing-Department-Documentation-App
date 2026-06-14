using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;

namespace PrototypingAndTestingRotoDST.Infrastructure.Persistence.Configurations
{
    public class TestOrderFmeaAttachmentConfiguration : IEntityTypeConfiguration<TestOrderFmeaAttachment>
    {
        public void Configure(EntityTypeBuilder<TestOrderFmeaAttachment> builder)
        {
            builder.ToTable("TestOrderFmeaAttachments");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.FileName)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(a => a.BlobUri)
                .IsRequired();

            builder.Property(a => a.Description)
                .HasMaxLength(1000);

            builder.HasOne(a => a.Fmea)
                .WithMany(f => f.Attachments)
                .HasForeignKey(a => a.FmeaId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
