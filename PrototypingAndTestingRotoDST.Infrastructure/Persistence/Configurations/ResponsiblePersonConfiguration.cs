using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

public class ResponsiblePersonConfiguration : IEntityTypeConfiguration<ResponsiblePerson>
{
    public void Configure(EntityTypeBuilder<ResponsiblePerson> builder)
    {
        builder.Property(r => r.FullName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.Email)
            .HasMaxLength(100);

        builder.Property(r => r.UserId)                   
            .IsRequired()
            .HasMaxLength(450);                            
    }
}
