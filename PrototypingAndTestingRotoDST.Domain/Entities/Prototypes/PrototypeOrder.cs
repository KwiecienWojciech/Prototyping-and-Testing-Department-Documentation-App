 using System;
using System.Collections.Generic;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes.Enums;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Domain.Entities.Prototypes
{
    public class PrototypeOrder
    {
        //test comment
        public int Id { get; set; }
        public string? ProductId { get; set; } 
        public string? CreatorName { get; set; }
        public string? CreatorEmail { get; set; }

        // Prototype definition
        public string? Name { get; set; }
        public string? PrototypePurpose { get; set; }
        public string? PrototypeDescription { get; set; }
        public PrototypeType PrototypeType { get; set; }
        public string? OrderedBy { get; set; } 

        //// Costs & Approvals
        //public string? EstimatedPrototypeCost { get; set; }
        //public string? CostCenter { get; set; }
        //public string? PrototypeApprovalPerson { get; set; }

        //// Quantity
        //public int? AmountOfPrototypes { get; set; }
        //public DateTime? DesiredPrototypeDeliveryDate { get; set; }

        //// Logistics
        //public string? ResposibleContactPerson { get; set; }
        //public string? SpecialStorageConditions { get; set; }

        //// Technical Details
        //public string? ManufacturingInsruction { get; set; }
        //public string? MaterialSpecification { get; set; }
        //public string? AssemblyInstruction { get; set; }

        //// Rest
        public string? AdditionalInfo { get; set; }

        //public ICollection<TestingLearningCard> TestingLearningCards { get; set; } = new List<TestingLearningCard>();
        public ICollection<PrototypeRevision> PrototypeRevisions { get; set; } = new List<PrototypeRevision>();
        public ICollection<PrototypeGeneralObservation> GeneralObservations { get; set; } = new List<PrototypeGeneralObservation>();

        public List<ManufacturingAttachment> ManufacturingAttachments { get; set; } = new();
        public List<ProcessQualityAttachment> ProcessQualityAttachments { get; set; } = new();
        public List<ProductQualityAttachment> ProductQualityAttachments { get; set; } = new();
        public List<TestingCenterAttachment> TestingCenterAttachments { get; set; } = new();
        public BomAttachment? BomAttachment { get; set; }
        public ICollection<TestOrder> TestOrders { get; set; } = new List<TestOrder>();
        public ICollection<PrototypePhoto> Photos { get; set; } = new List<PrototypePhoto>();
        public List<ComponentQualityLink> ComponentQualityLinks { get; set; } = new();
    }
}
 