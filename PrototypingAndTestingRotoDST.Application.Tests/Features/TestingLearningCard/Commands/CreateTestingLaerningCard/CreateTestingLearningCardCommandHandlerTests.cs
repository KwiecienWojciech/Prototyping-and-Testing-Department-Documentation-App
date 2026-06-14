using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Commands.CreateTestingLaerningCard;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Dtos;
using PrototypingAndTestingRotoDST.Application.TestingLearningCard.Commands.CreateTestingLaerningCard;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.TestingLearningCard.Commands.CreateTestingLaerningCard
{
    public class CreateTestingLearningCardCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldAddEntity_SaveChanges_AndReturnMappedDto()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var service = new Mock<ITestingLearningCardService>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var set = new Mock<DbSet<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard>>(MockBehavior.Strict);

            var command = new CreateTestingLearningCardCommand
            {
                TestOrderId = 10,
                CardCreator = "John Doe"
            };

            var entity = new PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard
            {
                // If your entity has required fields, paste it and I will fill 1:1
                TestOrderId = command.TestOrderId,
                CardCreator = command.CardCreator
            };

            var expected = new TestingLearningCardDto(); // if TestingLearningCardDto has required props, paste it and I will fill 1:1

            service.Setup(s => s.CreateTestingLearningCard(command))
                   .Returns(entity);

            context.SetupGet(c => c.TestingLearningCards)
                   .Returns(set.Object);

            set.Setup(s => s.Add(entity))
               .Returns((EntityEntry<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard>)null!);

            context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(1);

            mapper.Setup(m => m.Map<TestingLearningCardDto>(entity))
                  .Returns(expected);

            var handler = new CreateTestingLearningCardCommandHandler(context.Object, service.Object, mapper.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeSameAs(expected);

            service.Verify(s => s.CreateTestingLearningCard(command), Times.Once);
            context.VerifyGet(c => c.TestingLearningCards, Times.Once);
            set.Verify(s => s.Add(entity), Times.Once);
            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            mapper.Verify(m => m.Map<TestingLearningCardDto>(entity), Times.Once);

            service.VerifyNoOtherCalls();
            mapper.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPropagateException_WhenServiceThrows()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var service = new Mock<ITestingLearningCardService>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var command = new CreateTestingLearningCardCommand
            {
                TestOrderId = 10,
                CardCreator = "John Doe"
            };

            service.Setup(s => s.CreateTestingLearningCard(command))
                   .Throws(new InvalidOperationException("Create failed"));

            var handler = new CreateTestingLearningCardCommandHandler(context.Object, service.Object, mapper.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Create failed");

            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            service.Verify(s => s.CreateTestingLearningCard(command), Times.Once);

            service.VerifyNoOtherCalls();
            mapper.VerifyNoOtherCalls();
        }
    }
}
