using FluentAssertions;
using MediatR;
using Moq;
using Moq.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Commands.DeleteObservation;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Observations.Commands.DeleteObservation
{
    public class DeleteObservationCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldRemoveObservation_SaveChanges_AndReturnUnit_WhenObservationExists()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var observationService = new Mock<IObservationService>(MockBehavior.Strict);

            var existing = new Observation
            {
                Id = 5,
                Name = "Obs-1",
                TestOrderId = 10
            };

            context.Setup(c => c.Observations)
                   .ReturnsDbSet(new List<Observation> { existing });

            context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(1);

            observationService
                .Setup(s => s.RemoveObservation(It.Is<Observation>(o => o.Id == 5)));

            var handler = new DeleteObservationCommandHandler(context.Object, observationService.Object);

            var command = new DeleteObservationCommand { ObservationId = 5 };

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            observationService.Verify(s => s.RemoveObservation(It.Is<Observation>(o => o.Id == 5)), Times.Once);
            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenObservationDoesNotExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var observationService = new Mock<IObservationService>(MockBehavior.Strict);

            context.Setup(c => c.Observations)
                   .ReturnsDbSet(new List<Observation>());

            var handler = new DeleteObservationCommandHandler(context.Object, observationService.Object);

            var command = new DeleteObservationCommand { ObservationId = 999 };

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("Observation not found");

            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            observationService.Verify(s => s.RemoveObservation(It.IsAny<Observation>()), Times.Never);
        }
    }
}
