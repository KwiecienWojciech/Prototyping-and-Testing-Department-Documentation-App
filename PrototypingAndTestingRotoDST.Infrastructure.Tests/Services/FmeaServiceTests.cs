using FluentAssertions;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Commands.CreateFmea;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;
using PrototypingAndTestingRotoDST.Infrastructure.Services;
using Xunit;

namespace PrototypingAndTestingRotoDST.Infrastructure.Tests.Services
{
    public class FmeaServiceTests
    {
        [Fact]
        public void CreateFmea_ShouldReturnNewEntity_WithMappedFields()
        {
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var sut = new FmeaService(context.Object);

            var request = new CreateFmeaCommand
            {
                Name = "FMEA 1",
                Description = "Desc",
                TestOrderId = 123
            };

            var result = sut.CreateFmea(request);

            result.Should().NotBeNull();
            result.Name.Should().Be(request.Name);
            result.Description.Should().Be(request.Description);
            result.TestOrderId.Should().Be(request.TestOrderId);

            context.VerifyNoOtherCalls();
        }

        [Fact]
        public void UpdateFmea_ShouldUpdateExistingEntityFields()
        {
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var sut = new FmeaService(context.Object);

            var entity = new Fmea
            {
                Id = 10,
                Name = "Old",
                Description = "Old desc",
                TestOrderId = 123
            };

            var dto = new UpdateFmeaDto
            {
                Name = "New",
                Description = "New desc"
            };

            sut.UpdateFmea(entity, dto);

            entity.Name.Should().Be(dto.Name);
            entity.Description.Should().Be(dto.Description);

            context.VerifyNoOtherCalls();
        }

        [Fact]
        public void RemoveFmea_ShouldCallDbSetRemove_OnContext()
        {
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var set = new Mock<Microsoft.EntityFrameworkCore.DbSet<Fmea>>(MockBehavior.Strict);

            var entity = new Fmea { Id = 10 };

            set.Setup(s => s.Remove(entity))
                .Returns((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Fmea>)null!);

            context.SetupGet(x => x.fmeas).Returns(set.Object);

            var sut = new FmeaService(context.Object);

            sut.RemoveFmea(entity);

            context.VerifyGet(x => x.fmeas, Times.Once);
            set.Verify(s => s.Remove(entity), Times.Once);

            context.VerifyNoOtherCalls();
            set.VerifyNoOtherCalls();
        }
    }
}
