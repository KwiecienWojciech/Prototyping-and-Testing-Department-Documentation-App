using System;

namespace PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Dtos
{
    public class TestingLearningCardDto
    {
        public int Id { get; set; }

        // General card data
        public string? CardName { get; set; }
        public string? CardCreator { get; set; }
        public int TestOrderId { get; set; }

        // Test Card
        public string? TestCardHypothesis { get; set; }
        public string? TestCardTest { get; set; }
        public string? TestCardMetric { get; set; }
        public string? TestCardCriteria { get; set; }

        // Learning Card
        public string? LearningCardHypothesis { get; set; }
        public string? LearningCardObservation { get; set; }
        public string? LearningCardLearning { get; set; }
        public string? LearningCardDecision { get; set; }

        // Prototype assignment
        public bool IsPrototypeRequired { get; set; } = false;
        public string? PrototypeDescription { get; set; }
        public DateTime? PlannedBuildTime { get; set; }
        public DateTime? PlannedDecisionDate { get; set; }
        public int? PrototypeOrderId { get; set; }
        public string? PrototypeOrderName { get; set; } // Do wyświetlania nazwy wybranego prototypu

    }
}