using System;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Commands.CreateTestingLaerningCard;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services
{
    public class TestingLearningCardService : ITestingLearningCardService
    {
        private readonly IApplicationDbContext _context;

        public TestingLearningCardService(IApplicationDbContext context)
        {
            _context = context;
        }

        public TestingLearningCard CreateTestingLearningCard(CreateTestingLearningCardCommand request)
        {
            return new TestingLearningCard
            {
                TestOrderId = request.TestOrderId,
                CardCreator = request.CardCreator,

                // Puste na start — do późniejszego uzupełnienia
                CardName = null,
                TestCardHypothesis = null,
                TestCardTest = null,
                TestCardMetric = null,
                TestCardCriteria = null,
                LearningCardHypothesis = null,
                LearningCardObservation = null,
                LearningCardLearning = null,
                LearningCardDecision = null,

                // Nowe właściwości dotyczące prototypu
                IsPrototypeRequired = false,
                PrototypeDescription = null,
                PlannedBuildTime = null,
                PlannedDecisionDate = null,
                PrototypeOrderId = null
            };
        }

        public void RemoveTestingLearningCard(TestingLearningCard testingLearningCard)
        {
            _context.TestingLearningCards.Remove(testingLearningCard);
        }

        public void UpdateTestingLearningCard(TestingLearningCard testingLearningCard, UpdateTestingLearningCardDto dto)
        {
            testingLearningCard.CardName = dto.CardName;
            testingLearningCard.TestCardHypothesis = dto.TestCardHypothesis;
            testingLearningCard.TestCardTest = dto.TestCardTest;
            testingLearningCard.TestCardMetric = dto.TestCardMetric;
            testingLearningCard.TestCardCriteria = dto.TestCardCriteria;
            testingLearningCard.LearningCardHypothesis = dto.LearningCardHypothesis;
            testingLearningCard.LearningCardObservation = dto.LearningCardObservation;
            testingLearningCard.LearningCardLearning = dto.LearningCardLearning;
            testingLearningCard.LearningCardDecision = dto.LearningCardDecision;

            // Nowe właściwości związane z prototypem
            testingLearningCard.IsPrototypeRequired = dto.IsPrototypeRequired;
            testingLearningCard.PrototypeDescription = dto.PrototypeDescription;
            testingLearningCard.PlannedBuildTime = dto.PlannedBuildTime;
            testingLearningCard.PlannedDecisionDate = dto.PlannedDecisionDate;
            testingLearningCard.PrototypeOrderId = dto.PrototypeOrderId;  
        }
    }
}
