using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.ValidationAssignment.Dtos
{
    public class TestOrderForPrototypeDetailsDto
    {
        // Identity
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }

        // Creator
        public string? CreatorName { get; set; }
        public string? CreatorEmail { get; set; }

        // Timeline
        public DateTime? EstimatedEndDate { get; set; }

        // Project
        public int ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public string? ProjectCostCenter { get; set; }

        // Enums as strings
        public string? Priority { get; set; }
        public string? TestOrderStatus { get; set; }
    }
}
