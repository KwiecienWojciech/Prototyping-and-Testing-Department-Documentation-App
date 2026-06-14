using FluentAssertions;
using MediatR;
using Moq;
using Moq.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Commands.DeleteFmea;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.FMEA.Commands.DeleteFmea
{
    public class DeleteFmeaCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldRemoveFmea_SaveChanges_AndReturnUnit_WhenFmeaExists()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var fmeaService = new Mock<IFmeaService>(MockBehavior.Strict);

            var existing = new Fmea { Id = 5, Name = "FMEA-1", TestOrderId = 10 };

            context.Setup(c => c.fmeas)
                   .ReturnsDbSet(new List<Fmea> { existing });

            context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(1);

            fmeaService.Setup(s => s.RemoveFmea(It.Is<Fmea>(x => x.Id == 5)));

            var handler = new DeleteFmeaCommandHandler(context.Object, fmeaService.Object);
            var command = new DeleteFmeaCommand { FmeaId = 5 };

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            fmeaService.Verify(s => s.RemoveFmea(It.Is<Fmea>(x => x.Id == 5)), Times.Once);
            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenFmeaDoesNotExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var fmeaService = new Mock<IFmeaService>(MockBehavior.Strict);

            context.Setup(c => c.fmeas)
                   .ReturnsDbSet(new List<Fmea>());

            var handler = new DeleteFmeaCommandHandler(context.Object, fmeaService.Object);
            var command = new DeleteFmeaCommand { FmeaId = 999 };

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("Observation not found");

            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            fmeaService.Verify(s => s.RemoveFmea(It.IsAny<Fmea>()), Times.Never);
        }
    }
}
