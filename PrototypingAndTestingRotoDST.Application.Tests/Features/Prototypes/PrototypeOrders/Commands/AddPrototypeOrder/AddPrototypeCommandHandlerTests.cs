using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Commands.AddPrototypeOrder;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.PrototypeOrders.Commands.AddPrototypeOrder
{
    public class AddPrototypeCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCreateEntity_AddToDbSet_SaveChanges_AndReturnEntityId()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var currentUser = new Mock<ICurrentUserService>(MockBehavior.Strict);
            var prototypeOrderService = new Mock<IPrototypeOrdersService>(MockBehavior.Strict);
            var ownerService = new Mock<IOwnerService>(MockBehavior.Strict);

            var dto = new AddPrototypeOrderDto
            {
                Name = "Prototype A",
                ProductId = "P-001",
                PrototypePurpose = "Purpose",
                PrototypeDescription = "Description",
                PrototypeType = "Alpha"
            };

            var email = "user@company.com";
            currentUser.SetupGet(x => x.Email).Returns(email);

            var entity = new PrototypeOrder
            {
                Id = 123
            };

            prototypeOrderService
                .Setup(s => s.CreateTestOrder(dto, email))
                .Returns(entity);

            var setMock = new Mock<DbSet<PrototypeOrder>>(MockBehavior.Strict);

            // DbSet.Add returns EntityEntry<T> -> must return something for Strict mocks
            setMock.Setup(s => s.Add(entity))
                  .Returns((EntityEntry<PrototypeOrder>)null!);

            context.SetupGet(x => x.PrototypeOrders).Returns(setMock.Object);

            context
                .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var handler = new AddPrototypeCommandHandler(
                context.Object,
                currentUser.Object,
                prototypeOrderService.Object,
                ownerService.Object);

            var command = new AddPrototypeCommand(dto);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(entity.Id);

            currentUser.VerifyGet(x => x.Email, Times.Once);
            prototypeOrderService.Verify(s => s.CreateTestOrder(dto, email), Times.Once);

            context.VerifyGet(x => x.PrototypeOrders, Times.Once);
            setMock.Verify(s => s.Add(entity), Times.Once);
            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            // OwnerService currently not used (commented out)
            ownerService.VerifyNoOtherCalls();

            prototypeOrderService.VerifyNoOtherCalls();
            currentUser.VerifyNoOtherCalls();
        }
    }
}
