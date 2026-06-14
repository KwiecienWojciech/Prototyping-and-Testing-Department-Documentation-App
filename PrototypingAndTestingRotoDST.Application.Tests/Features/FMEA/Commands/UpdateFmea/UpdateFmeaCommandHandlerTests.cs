using AutoMapper;
using FluentAssertions;
using Moq;
using Moq.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Exceptions;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Commands.UpdateFmea;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.FMEA.Commands.UpdateFmea
{
    public class UpdateFmeaCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldUpdateFmea_SaveChanges_AndReturnMappedDto_WhenFmeaExists()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var fmeaService = new Mock<IFmeaService>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var existing = new Fmea
            {
                Id = 5,
                Name = "Old name",
                Description = "Old desc",
                TestOrderId = 10
            };

            context.Setup(c => c.fmeas)
                   .ReturnsDbSet(new List<Fmea> { existing });

            context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(1);

            var dto = new UpdateFmeaDto
            {
                Id = 5,
                Name = "New name",
                Description = "New desc"
            };

            var command = new UpdateFmeaCommand { Dto = dto };

            fmeaService.Setup(s => s.UpdateFmea(It.Is<Fmea>(f => f.Id == 5), dto));

            var expected = new FmeaDto(); // jeśli FmeaDto ma required pola, dopasujemy
            mapper.Setup(m => m.Map<FmeaDto>(It.Is<Fmea>(f => f.Id == 5)))
                  .Returns(expected);

            var handler = new UpdateFmeaCommandHandler(context.Object, fmeaService.Object, mapper.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeSameAs(expected);

            fmeaService.Verify(s => s.UpdateFmea(It.Is<Fmea>(f => f.Id == 5), dto), Times.Once);
            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            mapper.Verify(m => m.Map<FmeaDto>(It.Is<Fmea>(f => f.Id == 5)), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldThrowNotFoundException_WhenFmeaDoesNotExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var fmeaService = new Mock<IFmeaService>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            context.Setup(c => c.fmeas)
                   .ReturnsDbSet(new List<Fmea>());

            var command = new UpdateFmeaCommand
            {
                Dto = new UpdateFmeaDto
                {
                    Id = 999,
                    Name = "X",
                    Description = "Y"
                }
            };

            var handler = new UpdateFmeaCommandHandler(context.Object, fmeaService.Object, mapper.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>();

            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            fmeaService.Verify(s => s.UpdateFmea(It.IsAny<Fmea>(), It.IsAny<UpdateFmeaDto>()), Times.Never);
            mapper.Verify(m => m.Map<FmeaDto>(It.IsAny<Fmea>()), Times.Never);
        }
    }
}
