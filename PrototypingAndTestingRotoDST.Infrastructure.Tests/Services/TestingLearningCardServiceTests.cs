using System;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Commands.CreateTestingLaerningCard;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Infrastructure.Services;
using Xunit;

namespace PrototypingAndTestingRotoDST.Infrastructure.Tests.Services
{
    public class TestingLearningCardServiceTests
    {
        [Fact]
        public void CreateTestingLearningCard_ShouldCreateEntity_WithDefaults_AndCopyBaseFields()
        {
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var sut = new TestingLearningCardService(context.Object);

            var cmd = new CreateTestingLearningCardCommand
            {
                TestOrderId = 123,
                CardCreator = "John Doe"
            };

            var result = sut.CreateTestingLearningCard(cmd);

            result.Should().NotBeNull();
            result.TestOrderId.Should().Be(123);
            result.CardCreator.Should().Be("John Doe");

            result.CardName.Should().BeNull();
            result.TestCardHypothesis.Should().BeNull();
            result.TestCardTest.Should().BeNull();
            result.TestCardMetric.Should().BeNull();
            result.TestCardCriteria.Should().BeNull();
            result.LearningCardHypothesis.Should().BeNull();
            result.LearningCardObservation.Should().BeNull();
            result.LearningCardLearning.Should().BeNull();
            result.LearningCardDecision.Should().BeNull();

            result.IsPrototypeRequired.Should().BeFalse();
            result.PrototypeDescription.Should().BeNull();
            result.PlannedBuildTime.Should().BeNull();
            result.PlannedDecisionDate.Should().BeNull();
            result.PrototypeOrderId.Should().BeNull();
        }

        [Fact]
        public void RemoveTestingLearningCard_ShouldCallDbSetRemove()
        {
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var set = new Mock<DbSet<TestingLearningCard>>(MockBehavior.Strict);
            context.SetupGet(x => x.TestingLearningCards).Returns(set.Object);

            var entity = new TestingLearningCard { Id = 10 };

            set.Setup(s => s.Remove(entity))
               .Returns((EntityEntry<TestingLearningCard>)null!);

            var sut = new TestingLearningCardService(context.Object);

            sut.RemoveTestingLearningCard(entity);

            set.Verify(s => s.Remove(entity), Times.Once);
        }

        [Fact]
        public void UpdateTestingLearningCard_ShouldUpdateAllFields_FromDto()
        {
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var sut = new TestingLearningCardService(context.Object);

            var entity = new TestingLearningCard
            {
                Id = 10,
                CardName = "Old",
                TestCardHypothesis = "OldH",
                TestCardTest = "OldT",
                TestCardMetric = "OldM",
                TestCardCriteria = "OldC",
                LearningCardHypothesis = "OldLH",
                LearningCardObservation = "OldLO",
                LearningCardLearning = "OldLL",
                LearningCardDecision = "OldLD",
                IsPrototypeRequired = false,
                PrototypeDescription = "OldPD",
                PlannedBuildTime = new DateTime(2026, 1, 10),     // ✅ DateTime?
                PlannedDecisionDate = new DateTime(2026, 1, 21),  // ✅ DateTime?
                PrototypeOrderId = 111
            };

            var dto = new UpdateTestingLearningCardDto
            {
                CardName = "New Card",
                TestCardHypothesis = "New Hypothesis",
                TestCardTest = "New Test",
                TestCardMetric = "New Metric",
                TestCardCriteria = "New Criteria",
                LearningCardHypothesis = "New L-Hypothesis",
                LearningCardObservation = "New Observation",
                LearningCardLearning = "New Learning",
                LearningCardDecision = "New Decision",
                IsPrototypeRequired = true,
                PrototypeDescription = "Prototype desc",
                PlannedBuildTime = new DateTime(2026, 2, 5),      // ✅ DateTime?
                PlannedDecisionDate = new DateTime(2026, 2, 20),  // ✅ DateTime?
                PrototypeOrderId = 222
            };

            sut.UpdateTestingLearningCard(entity, dto);

            entity.CardName.Should().Be(dto.CardName);
            entity.TestCardHypothesis.Should().Be(dto.TestCardHypothesis);
            entity.TestCardTest.Should().Be(dto.TestCardTest);
            entity.TestCardMetric.Should().Be(dto.TestCardMetric);
            entity.TestCardCriteria.Should().Be(dto.TestCardCriteria);
            entity.LearningCardHypothesis.Should().Be(dto.LearningCardHypothesis);
            entity.LearningCardObservation.Should().Be(dto.LearningCardObservation);
            entity.LearningCardLearning.Should().Be(dto.LearningCardLearning);
            entity.LearningCardDecision.Should().Be(dto.LearningCardDecision);

            entity.IsPrototypeRequired.Should().BeTrue();
            entity.PrototypeDescription.Should().Be(dto.PrototypeDescription);
            entity.PlannedBuildTime.Should().Be(dto.PlannedBuildTime);
            entity.PlannedDecisionDate.Should().Be(dto.PlannedDecisionDate);
            entity.PrototypeOrderId.Should().Be(dto.PrototypeOrderId);
        }
    }
}
