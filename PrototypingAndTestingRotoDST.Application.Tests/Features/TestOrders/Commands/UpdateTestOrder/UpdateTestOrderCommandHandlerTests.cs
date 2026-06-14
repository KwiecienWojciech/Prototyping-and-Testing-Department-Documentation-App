using FluentAssertions;
using Moq;
using Moq.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Exceptions;
using PrototypingAndTestingRotoDST.Application.TestOrders.Commands.UpdateTestOrder;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using Xunit;
using AutoMapper;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.TestOrders.Commands.UpdateTestOrder
{
    public class UpdateTestOrderCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldThrowNotFoundException_WhenTestOrderDoesNotExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var mapper = new Mock<IMapper>(MockBehavior.Loose);
            var testOrderService = new Mock<ITestOrderService>(MockBehavior.Strict);
            var responsiblePeopleService = new Mock<IResponsiblePeopleService>(MockBehavior.Loose);
            var ownerService = new Mock<IOwnerService>(MockBehavior.Strict);

            context.Setup(c => c.TestOrders)
                   .ReturnsDbSet(new List<TestOrder>());

            var dto = new UpdateTestOrderDto
            {
                Id = 999,
                Name = "X",
                ProjectId = 1
            };

            var command = new UpdateTestOrderCommand(dto, "user@x.com", isAdmin: false);

            var handler = new UpdateTestOrderCommandHandler(
                context.Object,
                mapper.Object,
                testOrderService.Object,
                responsiblePeopleService.Object,
                ownerService.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>();

            testOrderService.Verify(s => s.UpdateTestOrderAsync(It.IsAny<TestOrder>(), It.IsAny<UpdateTestOrderDto>(), It.IsAny<bool>()), Times.Never);
            ownerService.Verify(s => s.UpdateOwnersForTestOrderAsync(It.IsAny<int>(), It.IsAny<List<string>>(), It.IsAny<CancellationToken>()), Times.Never);
            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ShouldUpdateTestOrder_SaveChanges_AndReturnUnit_WhenEntityExists_AndOwnersIsNull()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var mapper = new Mock<IMapper>(MockBehavior.Loose);
            var testOrderService = new Mock<ITestOrderService>(MockBehavior.Strict);
            var responsiblePeopleService = new Mock<IResponsiblePeopleService>(MockBehavior.Loose);
            var ownerService = new Mock<IOwnerService>(MockBehavior.Strict);

            var entity = new TestOrder
            {
                Id = 10,
                Name = "Old",
                ProjectId = 1,
                Report = null
            };

            context.Setup(c => c.TestOrders)
                   .ReturnsDbSet(new List<TestOrder> { entity });

            context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(1);

            var dto = new UpdateTestOrderDto
            {
                Id = 10,
                Name = "New",
                ProjectId = 2,
                SelectedOwnerIds = null // IMPORTANT: should skip owner update
            };

            var command = new UpdateTestOrderCommand(dto, "user@x.com", isAdmin: false);

            testOrderService
                .Setup(s => s.UpdateTestOrderAsync(entity, dto, false))
                .Returns(Task.CompletedTask);

            var handler = new UpdateTestOrderCommandHandler(
                context.Object,
                mapper.Object,
                testOrderService.Object,
                responsiblePeopleService.Object,
                ownerService.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(MediatR.Unit.Value);

            testOrderService.Verify(s => s.UpdateTestOrderAsync(entity, dto, false), Times.Once);

            ownerService.Verify(s => s.UpdateOwnersForTestOrderAsync(It.IsAny<int>(), It.IsAny<List<string>>(), It.IsAny<CancellationToken>()), Times.Never);

            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            testOrderService.VerifyNoOtherCalls();
            ownerService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldUpdateTestOrder_UpdateOwners_SaveChanges_AndReturnUnit_WhenOwnersProvided()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var mapper = new Mock<IMapper>(MockBehavior.Loose);
            var testOrderService = new Mock<ITestOrderService>(MockBehavior.Strict);
            var responsiblePeopleService = new Mock<IResponsiblePeopleService>(MockBehavior.Loose);
            var ownerService = new Mock<IOwnerService>(MockBehavior.Strict);

            var entity = new TestOrder
            {
                Id = 10,
                Name = "Old",
                ProjectId = 1,
                Report = null
            };

            context.Setup(c => c.TestOrders)
                   .ReturnsDbSet(new List<TestOrder> { entity });

            context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(1);

            var owners = new List<string> { "u1", "u2" };

            var dto = new UpdateTestOrderDto
            {
                Id = 10,
                Name = "New",
                ProjectId = 2,
                SelectedOwnerIds = owners
            };

            var command = new UpdateTestOrderCommand(dto, "admin@x.com", isAdmin: true);

            testOrderService
                .Setup(s => s.UpdateTestOrderAsync(entity, dto, true))
                .Returns(Task.CompletedTask);

            ownerService
                .Setup(s => s.UpdateOwnersForTestOrderAsync(entity.Id, owners, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new UpdateTestOrderCommandHandler(
                context.Object,
                mapper.Object,
                testOrderService.Object,
                responsiblePeopleService.Object,
                ownerService.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(MediatR.Unit.Value);

            testOrderService.Verify(s => s.UpdateTestOrderAsync(entity, dto, true), Times.Once);
            ownerService.Verify(s => s.UpdateOwnersForTestOrderAsync(entity.Id, owners, It.IsAny<CancellationToken>()), Times.Once);
            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            testOrderService.VerifyNoOtherCalls();
            ownerService.VerifyNoOtherCalls();
        }
    }
}
