using FluentAssertions;
using MediatR;
using Moq;
using Moq.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.TestOrders.Commands.DeleteTestOrder;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.TestOrders.Commands.DeleteTestOrder
{
    public class DeleteTestOrderCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldRemoveTestOrder_SaveChanges_AndReturnUnit_WhenEntityExists()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var service = new Mock<ITestOrderService>(MockBehavior.Strict);

            var existing = new TestOrder
            {
                Id = 5,
                Name = "TO-1",
                ProjectId = 10
            };

            context.Setup(c => c.TestOrders)
                   .ReturnsDbSet(new List<TestOrder> { existing });

            context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(1);

            service.Setup(s => s.RemoveTestOrder(It.Is<TestOrder>(x => x.Id == 5)));

            var handler = new DeleteTestOrderCommandHandler(context.Object, service.Object);

            var command = new DeleteTestOrderCommand(5);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            service.Verify(s => s.RemoveTestOrder(It.Is<TestOrder>(x => x.Id == 5)), Times.Once);
            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenEntityDoesNotExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var service = new Mock<ITestOrderService>(MockBehavior.Strict);

            context.Setup(c => c.TestOrders)
                   .ReturnsDbSet(new List<TestOrder>());

            var handler = new DeleteTestOrderCommandHandler(context.Object, service.Object);

            var command = new DeleteTestOrderCommand(999);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("Test order not found");

            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            service.Verify(s => s.RemoveTestOrder(It.IsAny<TestOrder>()), Times.Never);
        }
    }
}
