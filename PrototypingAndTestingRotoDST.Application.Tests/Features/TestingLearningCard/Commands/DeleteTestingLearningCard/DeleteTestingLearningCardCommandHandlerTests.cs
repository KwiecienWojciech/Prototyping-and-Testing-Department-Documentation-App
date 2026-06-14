using FluentAssertions;
using MediatR;
using Moq;
using Moq.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Commands.DeleteTestingLearningCard;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.TestingLearningCard.Commands.DeleteTestingLearningCard
{
    public class DeleteTestingLearningCardCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldRemoveTestingLearningCard_SaveChanges_AndReturnUnit_WhenEntityExists()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var service = new Mock<ITestingLearningCardService>(MockBehavior.Strict);

            var existing = new PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard
            {
                Id = 5,
                TestOrderId = 10,
                CardCreator = "John Doe"
            };

            context.Setup(c => c.TestingLearningCards)
                   .ReturnsDbSet(new List<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard> { existing });

            context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(1);

            service.Setup(s => s.RemoveTestingLearningCard(It.Is<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard>(x => x.Id == 5)));

            var handler = new DeleteTestingLearningCardCommandHandler(context.Object, service.Object);

            var command = new DeleteTestingLearningCardCommand
            {
                TestingLearningCardId = 5
            };

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            service.Verify(s => s.RemoveTestingLearningCard(It.Is<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard>(x => x.Id == 5)), Times.Once);
            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenEntityDoesNotExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var service = new Mock<ITestingLearningCardService>(MockBehavior.Strict);

            context.Setup(c => c.TestingLearningCards)
                   .ReturnsDbSet(new List<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard>());

            var handler = new DeleteTestingLearningCardCommandHandler(context.Object, service.Object);

            var command = new DeleteTestingLearningCardCommand
            {
                TestingLearningCardId = 999
            };

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("Observation not found");

            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            service.Verify(s => s.RemoveTestingLearningCard(It.IsAny<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard>()), Times.Never);
        }
    }
}
