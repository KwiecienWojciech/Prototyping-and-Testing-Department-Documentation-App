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
    public class TestOrderFmeaLinkConfiguration : IEntityTypeConfiguration<TestOrderFmeaLink>
    {
        public void Configure(EntityTypeBuilder<TestOrderFmeaLink> builder)
        {
            builder.ToTable("TestOrderFmeaLinks");

            builder.HasKey(l => l.Id);

            builder.Property(l => l.Url)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(l => l.Description)
                .HasMaxLength(1000);

            builder.HasOne(l => l.Fmea)
                .WithMany(f => f.Links)
                .HasForeignKey(l => l.FmeaId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
