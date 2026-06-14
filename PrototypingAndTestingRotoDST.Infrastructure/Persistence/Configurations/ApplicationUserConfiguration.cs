using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Infrastructure.Identity;

namespace PrototypingAndTestingRotoDST.Infrastructure.Persistence.Configurations
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.HasOne(u => u.BusinessRole)
                .WithMany()
                .HasForeignKey(u => u.BusinessRoleId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
