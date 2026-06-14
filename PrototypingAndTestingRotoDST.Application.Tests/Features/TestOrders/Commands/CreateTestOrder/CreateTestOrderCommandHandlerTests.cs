using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.TestOrders.Commands.CreateTestOrder;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.TestOrders.Commands.CreateTestOrder
{
    public class CreateTestOrderCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCreate_Add_Save_AssignOwner_AndReturnId_WhenEmailExists()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var currentUser = new Mock<ICurrentUserService>(MockBehavior.Strict);
            var testOrderService = new Mock<ITestOrderService>(MockBehavior.Strict);
            var ownerService = new Mock<IOwnerService>(MockBehavior.Strict);

            var set = new Mock<DbSet<TestOrder>>(MockBehavior.Strict);

            var dto = new CreateTestOrderDto
            {
                Name = "Test order 1",
                ProjectId = 10,
                Description = "Desc",
                EstimatedEndDate = new DateTime(2026, 02, 01)
            };

            var command = new CreateTestOrderCommand(dto);

            var email = "wojciech.kwiecien@rotofrank.com";
            currentUser.SetupGet(u => u.Email).Returns(email);

            var entity = new TestOrder
            {
                Id = 123,
                Name = dto.Name,
                ProjectId = dto.ProjectId,
                Description = dto.Description,
                EstimatedEndDate = dto.EstimatedEndDate
            };

            testOrderService
                .Setup(s => s.CreateTestOrder(dto, email))
                .Returns(entity);

            context.SetupGet(c => c.TestOrders).Returns(set.Object);

            set.Setup(s => s.Add(entity))
               .Returns((EntityEntry<TestOrder>)null!);

            context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(1);

            ownerService
                .Setup(s => s.AssignOwnerToTestOrderAsync(entity.Id, email, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new CreateTestOrderCommandHandler(
                context.Object,
                currentUser.Object,
                testOrderService.Object,
                ownerService.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(entity.Id);

            currentUser.VerifyGet(u => u.Email, Times.Once);

            testOrderService.Verify(s => s.CreateTestOrder(dto, email), Times.Once);
            context.VerifyGet(c => c.TestOrders, Times.Once);
            set.Verify(s => s.Add(entity), Times.Once);
            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            ownerService.Verify(s => s.AssignOwnerToTestOrderAsync(entity.Id, email, It.IsAny<CancellationToken>()), Times.Once);

            testOrderService.VerifyNoOtherCalls();
            ownerService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldCreate_Add_Save_AndReturnId_ButNotAssignOwner_WhenEmailIsEmpty()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var currentUser = new Mock<ICurrentUserService>(MockBehavior.Strict);
            var testOrderService = new Mock<ITestOrderService>(MockBehavior.Strict);
            var ownerService = new Mock<IOwnerService>(MockBehavior.Strict);

            var set = new Mock<DbSet<TestOrder>>(MockBehavior.Strict);

            var dto = new CreateTestOrderDto
            {
                Name = "Test order 1",
                ProjectId = 10,
                Description = "Desc",
                EstimatedEndDate = new DateTime(2026, 02, 01)
            };

            var command = new CreateTestOrderCommand(dto);

            var email = ""; // empty -> should skip assign owner
            currentUser.SetupGet(u => u.Email).Returns(email);

            var entity = new TestOrder
            {
                Id = 123,
                Name = dto.Name,
                ProjectId = dto.ProjectId,
                Description = dto.Description,
                EstimatedEndDate = dto.EstimatedEndDate
            };

            testOrderService
                .Setup(s => s.CreateTestOrder(dto, email))
                .Returns(entity);

            context.SetupGet(c => c.TestOrders).Returns(set.Object);

            set.Setup(s => s.Add(entity))
               .Returns((EntityEntry<TestOrder>)null!);

            context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(1);

            var handler = new CreateTestOrderCommandHandler(
                context.Object,
                currentUser.Object,
                testOrderService.Object,
                ownerService.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(entity.Id);

            currentUser.VerifyGet(u => u.Email, Times.Once);

            testOrderService.Verify(s => s.CreateTestOrder(dto, email), Times.Once);
            context.VerifyGet(c => c.TestOrders, Times.Once);
            set.Verify(s => s.Add(entity), Times.Once);
            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            ownerService.Verify(s => s.AssignOwnerToTestOrderAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);

            testOrderService.VerifyNoOtherCalls();
            ownerService.VerifyNoOtherCalls();
        }
    }
}
