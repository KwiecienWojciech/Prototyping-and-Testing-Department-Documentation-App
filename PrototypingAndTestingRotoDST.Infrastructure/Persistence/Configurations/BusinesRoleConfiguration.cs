using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Domain.Entities.Users;

namespace PrototypingAndTestingRotoDST.Infrastructure.Persistence.Configurations
{
    public class BusinesRoleConfiguration : IEntityTypeConfiguration<BusinessRole>
    {
        public void Configure(EntityTypeBuilder<BusinessRole> builder)
        {
            // Klucz główny
            builder.HasKey(br => br.Id);

            // Właściwość Name jest wymagana i ma maksymalną długość 100 znaków
            builder.Property(br => br.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            // Dodaj indeks unikalny po nazwie, żeby nie było duplikatów
            builder.HasIndex(br => br.Name)
                   .IsUnique();
        }
    }
}
