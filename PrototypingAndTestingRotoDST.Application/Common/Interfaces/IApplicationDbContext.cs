using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Domain.Entities.Logs;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;
using PrototypingAndTestingRotoDST.Domain.Entities.Users;
using PrototypingAndTestingRotoDST.Domain.Entities.Warehouse;
using System.Threading;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<TestOrder> TestOrders { get; }
        DbSet<Project> Projects { get; }
        DbSet<ResponsiblePerson> ResponsiblePeople { get; }
        DbSet<Comment> Comments { get; }
        public DbSet<Attachment> Attachments { get; set; }
        public DbSet<Observation> Observations { get; set; }
        public DbSet<ObservationAttachment> ObservationAttachments { get; set; }
        public DbSet<Box> Boxes { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<BoxItem> BoxItems { get; set; }
        public DbSet<Risk> Risks { get; set; }
        public DbSet<Owner> Owners { get; set; }
        public DbSet<TestOrderOwner> TestOrderOwners { get; set; }
        public DbSet<BusinessRole> BusinessRoles { get; set; }
        public DbSet<Fmea> fmeas { get; set; }
        public DbSet<TestOrderFmeaAttachment> testOrderFmeaAttachments { get; set; }
        public DbSet<TestOrderFmeaLink> testOrderFmeaLinks { get; set; }
        public DbSet<PrototypeOrder> PrototypeOrders { get; set; }
        public DbSet<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard> TestingLearningCards { get; set; }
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
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
