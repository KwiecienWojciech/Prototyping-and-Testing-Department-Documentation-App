using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using PrototypingAndTestingRotoDST.Infrastructure.Services.Prototypes;
using Xunit;

namespace PrototypingAndTestingRotoDST.Infrastructure.Tests.Services.Prototypes
{
    public class ComponentQualityLinkServiceTests : IDisposable
    {
        private readonly InternalTestDbContext _internalDb;
        private readonly Mock<IApplicationDbContext> _dbMock;
        private readonly ComponentQualityLinkService _sut;

        public ComponentQualityLinkServiceTests()
        {
            var options = new DbContextOptionsBuilder<InternalTestDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _internalDb = new InternalTestDbContext(options);
            _dbMock = new Mock<IApplicationDbContext>();

            // Mapowanie Mocka na bazę InMemory
            _dbMock.Setup(x => x.ComponentQualityLinks).Returns(_internalDb.ComponentQualityLinks);
            _dbMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .Returns((CancellationToken ct) => _internalDb.SaveChangesAsync(ct));

            _sut = new ComponentQualityLinkService(_dbMock.Object);
        }

        [Fact]
        public async Task CreateAsync_ShouldAddEntityCorrectly()
        {
            // Arrange
            var entity = new ComponentQualityLink
            {
                Id = 1,
                Description = "Test Report",
                Url = "http://test.com",
                PrototypeOrderId = 10
            };

            // Act
            var result = await _sut.CreateAsync(entity, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            var dbEntity = await _internalDb.ComponentQualityLinks.FindAsync(1);
            dbEntity.Should().NotBeNull();
            dbEntity!.PrototypeOrderId.Should().Be(10);
        }

        [Fact]
        public async Task DeleteAsync_ShouldRemoveEntity_WhenExists()
        {
            // Arrange
            var id = 5;
            _internalDb.ComponentQualityLinks.Add(new ComponentQualityLink { Id = id, Description = "To Delete", Url = "test.com" });
            await _internalDb.SaveChangesAsync();

            // Act
            await _sut.DeleteAsync(id, CancellationToken.None);

            // Assert
            var dbEntity = await _internalDb.ComponentQualityLinks.FindAsync(id);
            dbEntity.Should().BeNull();
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrowKeyNotFoundException_WhenMissing()
        {
            // Arrange
            int fakeId = 999;

            // Act
            Func<Task> act = async () => await _sut.DeleteAsync(fakeId, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<KeyNotFoundException>();
        }

        public void Dispose()
        {
            // Używamy try-catch w Dispose, żeby błędy czyszczenia bazy nie przesłaniały wyników testów
            try { _internalDb.Database.EnsureDeleted(); } catch { }
            _internalDb.Dispose();
        }

        // --- KLUCZOWA POPRAWKA TUTAJ ---
        private class InternalTestDbContext : DbContext
        {
            public InternalTestDbContext(DbContextOptions<InternalTestDbContext> options) : base(options) { }
            public DbSet<ComponentQualityLink> ComponentQualityLinks { get; set; } = null!;

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                // Mówimy EF Core: "W tym kontekście nie obchodzi mnie PrototypeOrder"
                // To zatrzymuje rekurencyjne przeszukiwanie modelu i błędy z TestOrderOwner
                modelBuilder.Entity<ComponentQualityLink>()
                    .Ignore(c => c.PrototypeOrder);

                base.OnModelCreating(modelBuilder);
            }
        }
    }
}