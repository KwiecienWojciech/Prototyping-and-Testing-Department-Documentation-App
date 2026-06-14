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
    public class FmeaConfiguration : IEntityTypeConfiguration<Fmea>
    {
        public void Configure(EntityTypeBuilder<Fmea> builder)
        {
            builder.ToTable("Fmeas");

            builder.HasKey(f => f.Id);

            builder.Property(f => f.Name)
                .HasMaxLength(100);

            builder.Property(f => f.Description)
                .HasMaxLength(1000);

            builder.HasOne(f => f.TestOrder)
                .WithMany(t => t.Fmeas)
                .HasForeignKey(f => f.TestOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(f => f.Attachments)
                .WithOne(a => a.Fmea)
                .HasForeignKey(a => a.FmeaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(f => f.Links)
                .WithOne(l => l.Fmea)
                .HasForeignKey(l => l.FmeaId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
