using AutoMapper;
using FluentAssertions;
using Moq;
using Moq.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Exceptions;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Commands.UpdateTestingLearningCard;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.TestingLearningCard.Commands.UpdateTestingLearningCard
{
    public class UpdateTestingLearningCardCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldUpdateEntity_SaveChanges_AndReturnMappedDto_WhenEntityExists()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var service = new Mock<ITestingLearningCardService>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var existing = new PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard
            {
                Id = 5,
                TestOrderId = 10,
                CardCreator = "John Doe",
                CardName = "Old Card"
            };

            context.Setup(c => c.TestingLearningCards)
                   .ReturnsDbSet(new List<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard> { existing });

            context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(1);

            var dto = new UpdateTestingLearningCardDto
            {
                Id = 5,
                CardName = "New Card",
                TestCardHypothesis = "H",
                TestCardTest = "T",
                TestCardMetric = "M",
                TestCardCriteria = "C",
                LearningCardHypothesis = "LH",
                LearningCardObservation = "LO",
                LearningCardLearning = "LL",
                LearningCardDecision = "LD",
                IsPrototypeRequired = true,
                PrototypeDescription = "Proto",
                PlannedBuildTime = new DateTime(2026, 01, 10),
                PlannedDecisionDate = new DateTime(2026, 01, 20),
                PrototypeOrderId = 123
            };

            var command = new UpdateTestingLearningCardCommand { Dto = dto };

            service.Setup(s => s.UpdateTestingLearningCard(
                It.Is<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard>(x => x.Id == 5),
                dto));

            var expected = new TestingLearningCardDto(); // if TestingLearningCardDto has required props, paste it and I will fill 1:1
            mapper.Setup(m => m.Map<TestingLearningCardDto>(
                    It.Is<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard>(x => x.Id == 5)))
                .Returns(expected);

            var handler = new UpdateTestingLearningCardCommandHandler(context.Object, service.Object, mapper.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeSameAs(expected);

            service.Verify(s => s.UpdateTestingLearningCard(
                It.Is<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard>(x => x.Id == 5),
                dto), Times.Once);

            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            mapper.Verify(m => m.Map<TestingLearningCardDto>(
                It.Is<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard>(x => x.Id == 5)), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldThrowNotFoundException_WhenEntityDoesNotExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var service = new Mock<ITestingLearningCardService>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            context.Setup(c => c.TestingLearningCards)
                   .ReturnsDbSet(new List<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard>());

            var command = new UpdateTestingLearningCardCommand
            {
                Dto = new UpdateTestingLearningCardDto
                {
                    Id = 999,
                    CardName = "Does not matter"
                }
            };

            var handler = new UpdateTestingLearningCardCommandHandler(context.Object, service.Object, mapper.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>();

            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            service.Verify(s => s.UpdateTestingLearningCard(
                It.IsAny<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard>(),
                It.IsAny<UpdateTestingLearningCardDto>()), Times.Never);

            mapper.Verify(m => m.Map<TestingLearningCardDto>(
                It.IsAny<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard>()), Times.Never);
        }
    }
}
