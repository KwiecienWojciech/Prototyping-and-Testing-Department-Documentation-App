using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Domain.Entities.Logs;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;
using PrototypingAndTestingRotoDST.Domain.Entities.Users;
using PrototypingAndTestingRotoDST.Domain.Entities.Warehouse;
using PrototypingAndTestingRotoDST.Infrastructure.Identity;

public class AppDbContext : IdentityDbContext<ApplicationUser>, IApplicationDbContext
{
    public AppDbContext(DbContextOptions options) : base(options) { }

    public DbSet<TestOrder> TestOrders { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<ResponsiblePerson> ResponsiblePeople { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<Attachment> Attachments { get; set; }
    public DbSet<Observation> Observations { get; set; }
    public DbSet<ObservationAttachment> ObservationAttachments { get; set; }
    public DbSet<Item> Items { get; set; } 
    public DbSet<Box> Boxes { get; set; }
    public DbSet<BoxItem> BoxItems { get; set; }
    public DbSet<Risk> Risks { get; set; }
    public DbSet<Owner> Owners { get; set; }
    public DbSet<TestOrderOwner> TestOrderOwners { get; set; }
    public DbSet<BusinessRole> BusinessRoles { get; set; }
    public DbSet<Fmea> fmeas { get; set; }
    public DbSet<TestOrderFmeaAttachment> testOrderFmeaAttachments { get; set; }
    public DbSet<TestOrderFmeaLink> testOrderFmeaLinks { get; set; }
    public DbSet<PrototypeOrder> PrototypeOrders { get; set; }
    public DbSet<TestingLearningCard> TestingLearningCards { get; set; }
    public DbSet<PrototypeRevision> PrototypeRevisions { get; set; }
    public DbSet<PrototypeGeneralObservation> PrototypeGeneralObservations { get; set; }
    public DbSet<PrototypeGeneralObservationAttachment> PrototypeGeneralObservationAttachments { get; set; }
    public DbSet<ManufacturingAttachment> ManufacturingAttachments { get; set; }
    public DbSet<ProcessQualityAttachment> ProcessQualityAttachments { get; set; }
    public DbSet<ProductQualityAttachment> ProductQualityAttachments { get; set; }
    public DbSet<TestingCenterAttachment> TestingCenterAttachments { get; set; }
    public DbSet<AttachmentDeletionLog> AttachmentDeletionLogs { get; set; }
    public DbSet<BomAttachment> BomAttachments { get; set; }
    public DbSet<PrototypePhoto> PrototypePhotos { get; set; }
    public DbSet<ComponentQualityLink> ComponentQualityLinks { get; set; }
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
