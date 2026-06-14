using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Observations.Commands;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Observations.Commands.CreateObservation
{
    public class CreateObservationCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldAddEntity_SaveChanges_AndReturnMappedDto()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var observationService = new Mock<IObservationService>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var observationsSet = new Mock<DbSet<Observation>>(MockBehavior.Strict);

            var command = new CreateObservationCommand
            {
                Name = "Obs 1",
                Description = "Some description",
                TestOrderId = 10
            };

            var entity = new Observation
            {
                Id = 0,
                Name = command.Name,
                Description = command.Description,
                TestOrderId = command.TestOrderId
            };

            var expectedDto = new ObservationDto(); // if ObservationDto has required props, paste it and I will fill 1:1

            observationService
                .Setup(s => s.CreateObservation(command))
                .Returns(entity);

            context.SetupGet(c => c.Observations)
                   .Returns(observationsSet.Object);

            observationsSet
                .Setup(s => s.Add(entity))
                .Returns((EntityEntry<Observation>)null!);

            context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(1);

            mapper.Setup(m => m.Map<ObservationDto>(entity))
                  .Returns(expectedDto);

            var handler = new CreateObservationCommandHandler(context.Object, observationService.Object, mapper.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeSameAs(expectedDto);

            observationService.Verify(s => s.CreateObservation(command), Times.Once);
            context.VerifyGet(c => c.Observations, Times.Once);
            observationsSet.Verify(s => s.Add(entity), Times.Once);
            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            mapper.Verify(m => m.Map<ObservationDto>(entity), Times.Once);

            observationService.VerifyNoOtherCalls();
            mapper.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPropagateException_WhenServiceThrows()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var observationService = new Mock<IObservationService>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var command = new CreateObservationCommand
            {
                Name = "Obs 1",
                Description = "Some description",
                TestOrderId = 10
            };

            observationService
                .Setup(s => s.CreateObservation(command))
                .Throws(new InvalidOperationException("Create failed"));

            var handler = new CreateObservationCommandHandler(context.Object, observationService.Object, mapper.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Create failed");

            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            observationService.Verify(s => s.CreateObservation(command), Times.Once);

            observationService.VerifyNoOtherCalls();
            mapper.VerifyNoOtherCalls();
        }
    }
}
