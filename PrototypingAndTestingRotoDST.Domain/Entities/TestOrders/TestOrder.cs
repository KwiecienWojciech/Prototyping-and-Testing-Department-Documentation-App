                         using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using System.Xml.Linq;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;
using PrototypingAndTestingRotoDST.Domain.Enums;

namespace PrototypingAndTestingRotoDST.Domain.Entities.TestOrders
{
    public class TestOrder
    {
        public int Id { get; set; }
        // Idea and main information
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int ProjectId { get; set; }
        public Project Project { get; set; }
        public string? CreatorName { get; set; }
        public string? CreatorEmail { get; set; }  
        public Priority? Priority { get; set; } 
        public TestOrderStatus? TestOrderStatus { get; set; } 
        public DateTime? EstimatedEndDate { get; set; }   
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public List<Attachment> Attachments { get; set; } = new();
        public List<Observation> Observations { get; set; } = new();
        public TestOrderReport? Report { get; set; }
        public ICollection<Risk> Risks { get; set; } = new List<Risk>();
        public ICollection<TestOrderOwner> TestOrderOwners { get; set; } = new List<TestOrderOwner>();
        public ICollection<Fmea> Fmeas { get; set; } = new List<Fmea>();
        public ICollection<TestingLearningCard> TestingLearningCards { get; set; } = new List<TestingLearningCard>();
        public int? PrototypeOrderId { get; set; }
        public PrototypeOrder? PrototypeOrder { get; set; }

    }
}
