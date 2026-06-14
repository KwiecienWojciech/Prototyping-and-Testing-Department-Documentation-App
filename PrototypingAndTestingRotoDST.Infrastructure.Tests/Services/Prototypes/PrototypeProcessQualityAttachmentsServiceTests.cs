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
    public class PrototypeProcessQualityAttachmentsServiceTests : IDisposable
    {
        private readonly InternalTestDbContext _internalDb;
        private readonly Mock<IApplicationDbContext> _dbMock;
        private readonly Mock<IAzureBlobService> _blobMock;
        private readonly Mock<IAttachmentDeletionLogger> _loggerMock;
        private readonly IConfiguration _configuration;
        private readonly PrototypeProcessQualityAttachmentsService _sut;

        public PrototypeProcessQualityAttachmentsServiceTests()
        {
            // 1. Konfiguracja bazy w pamięci
            var options = new DbContextOptionsBuilder<InternalTestDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _internalDb = new InternalTestDbContext(options);

            // 2. Mockowanie interfejsu bazy (przekierowanie na bazę w pamięci)
            _dbMock = new Mock<IApplicationDbContext>();
            _dbMock.Setup(x => x.ProcessQualityAttachments).Returns(_internalDb.ProcessQualityAttachments);
            _dbMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .Returns((CancellationToken ct) => _internalDb.SaveChangesAsync(ct));

            // 3. Pozostałe zależności
            _blobMock = new Mock<IAzureBlobService>(MockBehavior.Strict);
            _loggerMock = new Mock<IAttachmentDeletionLogger>(MockBehavior.Strict);

            var configValues = new Dictionary<string, string?>
            {
                ["AzureStorage:PrototypingProcessQualityAttachmentsContainerName"] = "process-quality-container"
            };
            _configuration = new ConfigurationBuilder().AddInMemoryCollection(configValues!).Build();

            _sut = new PrototypeProcessQualityAttachmentsService(
                _blobMock.Object,
                _dbMock.Object,
                _configuration,
                _loggerMock.Object);
        }

        [Fact]
        public async Task CreateAndUploadAsync_ShouldUploadFileAndReturnSavedEntity()
        {
            // Arrange
            var fileName = "quality_report.pdf";
            var prototypeOrderId = 10;
            var description = "Test Report";
            var uploadedBy = "Test User";
            var blobUri = "https://roto.blob/quality_report.pdf";

            var fileMock = new Mock<IFormFile>();
            var ms = new MemoryStream(new byte[] { 1, 2, 3 });
            fileMock.Setup(f => f.OpenReadStream()).Returns(ms);
            fileMock.SetupGet(f => f.FileName).Returns(fileName);
            fileMock.SetupGet(f => f.Length).Returns(ms.Length);
            fileMock.SetupGet(f => f.ContentType).Returns("application/pdf");

            _blobMock.Setup(b => b.UploadAsync(
                It.IsAny<Stream>(),
                fileName,
                $"prototypeorder_{prototypeOrderId}",
                "application/pdf",
                description,
                "process-quality-container"))
                .ReturnsAsync(blobUri);

            // Act
            var result = await _sut.CreateAndUploadAsync(fileMock.Object, prototypeOrderId, description, uploadedBy, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.BlobUri.Should().Be(blobUri);
            result.UploadedBy.Should().Be(uploadedBy);

            var dbEntity = await _internalDb.ProcessQualityAttachments.FindAsync(result.Id);
            dbEntity.Should().NotBeNull();
            dbEntity!.FileName.Should().Be(fileName);
        }

        [Fact]
        public async Task DeleteAttachmentAsync_ShouldPerformCleanupAndLogDeletion()
        {
            // Arrange
            var attachmentId = 50;
            var protoOrderId = 100;
            var blobUri = "https://roto.blob/to_delete.png";
            var deletedBy = "Admin Deleter";

            var attachment = new ProcessQualityAttachment
            {
                Id = attachmentId,
                FileName = "to_delete.png",
                BlobUri = blobUri,
                PrototypeOrderId = protoOrderId,
                UploadedBy = "Original Creator",
                UploadedAt = DateTime.UtcNow,
                PrototypeOrder = new PrototypeOrder
                {
                    Id = protoOrderId,
                    Name = "Prototype A",
                    ProductId = "PRD-999"
                }
            };

            _internalDb.ProcessQualityAttachments.Add(attachment);
            await _internalDb.SaveChangesAsync();

            _blobMock.Setup(b => b.DeleteAsync(blobUri, "process-quality-container"))
                .Returns(Task.CompletedTask);

            _loggerMock.Setup(l => l.LogAsync(
                "ProcessQuality",
                attachmentId,
                protoOrderId,
                "to_delete.png",
                deletedBy,
                "Prototype A",
                "PRD-999",
                It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Act
            await _sut.DeleteAttachmentAsync(attachmentId, deletedBy, CancellationToken.None);

            // Assert
            _blobMock.VerifyAll();
            _loggerMock.VerifyAll();

            var dbEntity = await _internalDb.ProcessQualityAttachments.FindAsync(attachmentId);
            dbEntity.Should().BeNull();
        }

        [Fact]
        public async Task DeleteAttachmentAsync_ShouldThrowException_WhenNotFound()
        {
            // Act
            Func<Task> act = async () => await _sut.DeleteAttachmentAsync(999, "User", CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>().WithMessage("Process Quality attachment not found");
        }

        public void Dispose()
        {
            try { _internalDb.Database.EnsureDeleted(); } catch { }
            _internalDb.Dispose();
        }

        // --- Kontekst do testów InMemory ---
        private class InternalTestDbContext : DbContext
        {
            public InternalTestDbContext(DbContextOptions<InternalTestDbContext> options) : base(options) { }

            public DbSet<ProcessQualityAttachment> ProcessQualityAttachments { get; set; } = null!;
            public DbSet<PrototypeOrder> PrototypeOrders { get; set; } = null!;

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                // Ignorujemy encje bez kluczy, które mogłyby blokować bazę InMemory
                modelBuilder.Ignore<TestOrderOwner>();

                modelBuilder.Entity<PrototypeOrder>().HasKey(p => p.Id);
                modelBuilder.Entity<ProcessQualityAttachment>().HasKey(a => a.Id);

                base.OnModelCreating(modelBuilder);
            }
        }
    }
}