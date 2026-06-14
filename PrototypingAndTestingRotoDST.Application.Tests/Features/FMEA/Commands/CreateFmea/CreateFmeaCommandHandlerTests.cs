using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Commands.CreateFmea;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.FMEA.Commands.CreateFmea
{
    public class CreateFmeaCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldAddEntity_SaveChanges_AndReturnMappedDto()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var fmeaService = new Mock<IFmeaService>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var fmeasSet = new Mock<DbSet<Fmea>>(MockBehavior.Strict);

            var command = new CreateFmeaCommand
            {
                Name = "Leak test",
                Description = "Some description",
                TestOrderId = 10
            };

            var entity = new Fmea
            {
                Id = 0,
                Name = command.Name,
                Description = command.Description,
                TestOrderId = command.TestOrderId
            };

            var expectedDto = new FmeaDto(); // adjust if your FmeaDto has required properties

            fmeaService
                .Setup(s => s.CreateFmea(command))
                .Returns(entity);

            context
                .SetupGet(c => c.fmeas)
                .Returns(fmeasSet.Object);

            // IMPORTANT: DbSet.Add returns EntityEntry<Fmea>, so we must return something for Strict mocks.
            fmeasSet
                .Setup(s => s.Add(entity))
                .Returns((EntityEntry<Fmea>)null!);

            context
                .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            mapper
                .Setup(m => m.Map<FmeaDto>(entity))
                .Returns(expectedDto);

            var handler = new CreateFmeaCommandHandler(context.Object, fmeaService.Object, mapper.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeSameAs(expectedDto);

            fmeaService.Verify(s => s.CreateFmea(command), Times.Once);
            context.VerifyGet(c => c.fmeas, Times.Once);
            fmeasSet.Verify(s => s.Add(entity), Times.Once);
            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            mapper.Verify(m => m.Map<FmeaDto>(entity), Times.Once);

            mapper.VerifyNoOtherCalls();
            fmeaService.VerifyNoOtherCalls();
            context.VerifyNoOtherCalls();
            fmeasSet.VerifyNoOtherCalls();
        }
    }
}
