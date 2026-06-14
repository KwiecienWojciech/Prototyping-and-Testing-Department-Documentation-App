using System;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Domain.Entities.TestOrders
{
    public class TestingLearningCard
    {
        public int Id { get; set; }

        public string? CardCreator { get; set; }

        // Ogólna nazwa karty
        public string? CardName { get; set; }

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

        // Relacja z TestOrder
        public int TestOrderId { get; set; }
        public TestOrder TestOrder { get; set; } = null!;

        // Pola związane z prototypem
        public bool IsPrototypeRequired { get; set; } = false;
        public string? PrototypeDescription { get; set; }
        public DateTime? PlannedBuildTime { get; set; }
        public DateTime? PlannedDecisionDate { get; set; }
        // Prototype assignment (relacja z PrototypeOrder)
        public int? PrototypeOrderId { get; set; }
        public PrototypeOrder? PrototypeOrder { get; set; }
    }
}
