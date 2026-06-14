using AutoMapper;
using FluentAssertions;
using Moq;
using Moq.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Exceptions;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Commands.UpdateObservation;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Observations.Commands.UpdateObservation
{
    public class UpdateObservationCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldUpdateObservation_SaveChanges_AndReturnMappedDto_WhenObservationExists()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var observationService = new Mock<IObservationService>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var existing = new Observation
            {
                Id = 5,
                Name = "Old name",
                Description = "Old desc",
                TestOrderId = 10
            };

            context.Setup(c => c.Observations)
                   .ReturnsDbSet(new List<Observation> { existing });

            context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(1);

            var dto = new UpdateObservationDto
            {
                Id = 5,
                Name = "New name",
                Description = "New desc"
            };

            var command = new UpdateObservationCommand { Dto = dto };

            observationService
                .Setup(s => s.UpdateObservation(It.Is<Observation>(o => o.Id == 5), dto));

            var expected = new ObservationDto(); // jeśli ObservationDto ma required pola, podeślij definicję -> dopasuję 1:1
            mapper
                .Setup(m => m.Map<ObservationDto>(It.Is<Observation>(o => o.Id == 5)))
                .Returns(expected);

            var handler = new UpdateObservationCommandHandler(context.Object, observationService.Object, mapper.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeSameAs(expected);

            observationService.Verify(s => s.UpdateObservation(It.Is<Observation>(o => o.Id == 5), dto), Times.Once);
            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            mapper.Verify(m => m.Map<ObservationDto>(It.Is<Observation>(o => o.Id == 5)), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldThrowNotFoundException_WhenObservationDoesNotExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var observationService = new Mock<IObservationService>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            context.Setup(c => c.Observations)
                   .ReturnsDbSet(new List<Observation>());

            var command = new UpdateObservationCommand
            {
                Dto = new UpdateObservationDto
                {
                    Id = 999,
                    Name = "X",
                    Description = "Y"
                }
            };

            var handler = new UpdateObservationCommandHandler(context.Object, observationService.Object, mapper.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>();

            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            observationService.Verify(s => s.UpdateObservation(It.IsAny<Observation>(), It.IsAny<UpdateObservationDto>()), Times.Never);
            mapper.Verify(m => m.Map<ObservationDto>(It.IsAny<Observation>()), Times.Never);
        }
    }
}
