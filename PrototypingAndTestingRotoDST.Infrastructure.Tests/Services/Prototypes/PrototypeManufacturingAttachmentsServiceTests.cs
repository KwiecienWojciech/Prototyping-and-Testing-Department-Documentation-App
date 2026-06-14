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
    public class PrototypeManufacturingAttachmentsServiceTests : IDisposable
    {
        private readonly InternalTestDbContext _internalDb;
        private readonly Mock<IApplicationDbContext> _dbMock;
        private readonly Mock<IAzureBlobService> _blobMock;
        private readonly Mock<IAttachmentDeletionLogger> _loggerMock;
        private readonly IConfiguration _configuration;
        private readonly PrototypeManufacturingAttachmentsService _sut;

        public PrototypeManufacturingAttachmentsServiceTests()
        {
            var options = new DbContextOptionsBuilder<InternalTestDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _internalDb = new InternalTestDbContext(options);

            _dbMock = new Mock<IApplicationDbContext>();
            _dbMock.Setup(x => x.ManufacturingAttachments).Returns(_internalDb.ManufacturingAttachments);
            _dbMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .Returns((CancellationToken ct) => _internalDb.SaveChangesAsync(ct));

            _blobMock = new Mock<IAzureBlobService>(MockBehavior.Strict);
            _loggerMock = new Mock<IAttachmentDeletionLogger>(MockBehavior.Strict);

            var configValues = new Dictionary<string, string?>
            {
                ["AzureStorage:PrototypingManufacturingAttachmentsContainerName"] = "test-container"
            };
            _configuration = new ConfigurationBuilder().AddInMemoryCollection(configValues!).Build();

            _sut = new PrototypeManufacturingAttachmentsService(
                _blobMock.Object,
                _dbMock.Object,
                _configuration,
                _loggerMock.Object);
        }

        [Fact]
        public async Task CreateAndUploadAsync_ShouldUploadFileAndSaveToDb()
        {
            // Arrange
            var fileName = "drawing.dwg";
            var protoOrderId = 123;
            var uploadedBy = "Test User";
            var blobUri = "https://roto.blob/drawing.dwg";

            var fileMock = new Mock<IFormFile>();
            var ms = new MemoryStream(new byte[] { 1, 2, 3 });
            fileMock.Setup(f => f.OpenReadStream()).Returns(ms);
            fileMock.SetupGet(f => f.FileName).Returns(fileName);
            fileMock.SetupGet(f => f.Length).Returns(ms.Length);
            fileMock.SetupGet(f => f.ContentType).Returns("application/octet-stream");

            _blobMock.Setup(b => b.UploadAsync(It.IsAny<Stream>(), fileName, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), "test-container"))
                .ReturnsAsync(blobUri);

            // Act
            var result = await _sut.CreateAndUploadAsync(fileMock.Object, protoOrderId, "desc", uploadedBy, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.UploadedBy.Should().Be(uploadedBy);
        }

        [Fact]
        public async Task DeleteAttachmentAsync_ShouldPerformFullCleanup_WhenExists()
        {
            // Arrange
            var attachmentId = 101;
            var protoOrderId = 202;
            var blobUri = "https://roto.blob/file_to_delete.pdf";
            var deletedBy = "Deleter User";

            // POPRAWKA: Dodano wymagane pole 'UploadedBy' (i inne niezbędne) do obiektu początkowego
            var attachment = new ManufacturingAttachment
            {
                Id = attachmentId,
                FileName = "file_to_delete.pdf",
                BlobUri = blobUri,
                PrototypeOrderId = protoOrderId,
                UploadedBy = "Original Creator", // <-- To pole było przyczyną błędu
                UploadedAt = DateTime.UtcNow,
                PrototypeOrder = new PrototypeOrder
                {
                    Id = protoOrderId,
                    Name = "Proto-1",
                    ProductId = "PRD-1"
                }
            };

            _internalDb.ManufacturingAttachments.Add(attachment);
            await _internalDb.SaveChangesAsync();

            _blobMock.Setup(b => b.DeleteAsync(blobUri, "test-container"))
                .Returns(Task.CompletedTask);

            _loggerMock.Setup(l => l.LogAsync("Manufacturing", attachmentId, protoOrderId, "file_to_delete.pdf", deletedBy, "Proto-1", "PRD-1", It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Act
            await _sut.DeleteAttachmentAsync(attachmentId, deletedBy, CancellationToken.None);

            // Assert
            var deletedInDb = await _internalDb.ManufacturingAttachments.FindAsync(attachmentId);
            deletedInDb.Should().BeNull();
        }

        [Fact]
        public async Task DeleteAttachmentAsync_ShouldThrowException_WhenIdDoesNotExist()
        {
            // Act
            Func<Task> act = async () => await _sut.DeleteAttachmentAsync(99999, "User", CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>().WithMessage("Manufacturing attachment not found");
        }

        public void Dispose()
        {
            try { _internalDb.Database.EnsureDeleted(); } catch { }
            _internalDb.Dispose();
        }

        private class InternalTestDbContext : DbContext
        {
            public InternalTestDbContext(DbContextOptions<InternalTestDbContext> options) : base(options) { }

            public DbSet<ManufacturingAttachment> ManufacturingAttachments { get; set; } = null!;
            public DbSet<PrototypeOrder> PrototypeOrders { get; set; } = null!;

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.Ignore<TestOrderOwner>();
                modelBuilder.Entity<PrototypeOrder>().HasKey(p => p.Id);

                // Zapewnienie, że ManufacturingAttachment ma klucz i wymagane pola
                modelBuilder.Entity<ManufacturingAttachment>().HasKey(m => m.Id);

                base.OnModelCreating(modelBuilder);
            }
        }
    }
}