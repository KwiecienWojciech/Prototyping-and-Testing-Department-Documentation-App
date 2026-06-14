using System;

namespace PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Dtos
{
    public class UpdateTestingLearningCardDto
    {
        public int Id { get; set; }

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

        // Nowe pola związane z prototypem
        public bool IsPrototypeRequired { get; set; } = false;
        public string? PrototypeDescription { get; set; }
        public DateTime? PlannedBuildTime { get; set; }
        public DateTime? PlannedDecisionDate { get; set; }
        public int? PrototypeOrderId { get; set; }

    }
}
