using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Logs;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Infrastructure.Services.Prototypes;
using Xunit;

namespace PrototypingAndTestingRotoDST.Infrastructure.Tests.Services.Prototypes
{
    public class PrototypeProductQualityAttachmentsServiceTests : IDisposable
    {
        private readonly InternalTestDbContext _internalDb;
        private readonly Mock<IApplicationDbContext> _dbMock;
        private readonly Mock<IAzureBlobService> _blobMock;
        private readonly Mock<IAttachmentDeletionLogger> _loggerMock;
        private readonly IConfiguration _configuration;
        private readonly PrototypeProductQualityAttachmentsService _sut;

        public PrototypeProductQualityAttachmentsServiceTests()
        {
            // 1. Konfiguracja bazy danych InMemory
            var options = new DbContextOptionsBuilder<InternalTestDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _internalDb = new InternalTestDbContext(options);

            // 2. Mockowanie interfejsu bazy danych
            _dbMock = new Mock<IApplicationDbContext>();
            _dbMock.Setup(x => x.ProductQualityAttachments).Returns(_internalDb.ProductQualityAttachments);
            _dbMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .Returns((CancellationToken ct) => _internalDb.SaveChangesAsync(ct));

            // 3. Mockowanie zależności zewnętrznych
            _blobMock = new Mock<IAzureBlobService>(MockBehavior.Strict);
            _loggerMock = new Mock<IAttachmentDeletionLogger>(MockBehavior.Strict);

            var configValues = new Dictionary<string, string?>
            {
                ["AzureStorage:PrototypingProductQualityAttachmentsContainerName"] = "product-quality-container"
            };
            _configuration = new ConfigurationBuilder().AddInMemoryCollection(configValues!).Build();

            _sut = new PrototypeProductQualityAttachmentsService(
                _blobMock.Object,
                _dbMock.Object,
                _configuration,
                _loggerMock.Object);
        }

        [Fact]
        public async Task CreateAndUploadAsync_ShouldUploadBlobAndSaveRecord()
        {
            // Arrange
            var fileName = "spec_v1.pdf";
            var protoOrderId = 55;
            var description = "Quality Specs";
            var uploadedBy = "Engineer Bob";
            var blobUri = "https://roto.blob/spec_v1.pdf";

            var fileMock = new Mock<IFormFile>();
            var ms = new MemoryStream(new byte[] { 0, 1, 2 });
            fileMock.Setup(f => f.OpenReadStream()).Returns(ms);
            fileMock.SetupGet(f => f.FileName).Returns(fileName);
            fileMock.SetupGet(f => f.Length).Returns(ms.Length);
            fileMock.SetupGet(f => f.ContentType).Returns("application/pdf");

            _blobMock.Setup(b => b.UploadAsync(
                It.IsAny<Stream>(),
                fileName,
                $"prototypeorder_{protoOrderId}",
                "application/pdf",
                description,
                "product-quality-container"))
                .ReturnsAsync(blobUri);

            // Act
            var result = await _sut.CreateAndUploadAsync(fileMock.Object, protoOrderId, description, uploadedBy, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.UploadedBy.Should().Be(uploadedBy);
            result.BlobUri.Should().Be(blobUri);

            var dbRecord = await _internalDb.ProductQualityAttachments.FindAsync(result.Id);
            dbRecord.Should().NotBeNull();
            dbRecord!.Description.Should().Be(description);
        }

        [Fact]
        public async Task DeleteAttachmentAsync_ShouldCleanUpEverything_WhenExists()
        {
            // Arrange
            var attachmentId = 777;
            var protoOrderId = 888;
            var blobUri = "https://roto.blob/old_report.pdf";
            var deletedBy = "Quality Manager";

            var attachment = new ProductQualityAttachment
            {
                Id = attachmentId,
                FileName = "old_report.pdf",
                BlobUri = blobUri,
                PrototypeOrderId = protoOrderId,
                UploadedBy = "Former User",
                UploadedAt = DateTime.UtcNow,
                PrototypeOrder = new PrototypeOrder
                {
                    Id = protoOrderId,
                    Name = "Proto-X",
                    ProductId = "PRD-X"
                }
            };

            _internalDb.ProductQualityAttachments.Add(attachment);
            await _internalDb.SaveChangesAsync();

            _blobMock.Setup(b => b.DeleteAsync(blobUri, "product-quality-container"))
                .Returns(Task.CompletedTask);

            _loggerMock.Setup(l => l.LogAsync(
                "ProductQuality",
                attachmentId,
                protoOrderId,
                "old_report.pdf",
                deletedBy,
                "Proto-X",
                "PRD-X",
                It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Act
            await _sut.DeleteAttachmentAsync(attachmentId, deletedBy, CancellationToken.None);

            // Assert
            _blobMock.VerifyAll();
            _loggerMock.VerifyAll();

            var deletedInDb = await _internalDb.ProductQualityAttachments.FindAsync(attachmentId);
            deletedInDb.Should().BeNull();
        }

        [Fact]
        public async Task DeleteAttachmentAsync_ShouldThrowException_WhenIdIsMissing()
        {
            // Act
            Func<Task> act = async () => await _sut.DeleteAttachmentAsync(123, "User", CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>().WithMessage("Product Quality attachment not found");
        }

        public void Dispose()
        {
            try { _internalDb.Database.EnsureDeleted(); } catch { }
            _internalDb.Dispose();
        }

        // --- Kontekst pomocniczy dla bazy InMemory ---
        private class InternalTestDbContext : DbContext
        {
            public InternalTestDbContext(DbContextOptions<InternalTestDbContext> options) : base(options) { }

            public DbSet<ProductQualityAttachment> ProductQualityAttachments { get; set; } = null!;
            public DbSet<PrototypeOrder> PrototypeOrders { get; set; } = null!;

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                // Ignorujemy encje bez kluczy (TestOrderOwner), aby uniknąć błędów modelu EF
                modelBuilder.Ignore<TestOrderOwner>();

                modelBuilder.Entity<PrototypeOrder>().HasKey(p => p.Id);
                modelBuilder.Entity<ProductQualityAttachment>().HasKey(a => a.Id);

                base.OnModelCreating(modelBuilder);
            }
        }
    }
}