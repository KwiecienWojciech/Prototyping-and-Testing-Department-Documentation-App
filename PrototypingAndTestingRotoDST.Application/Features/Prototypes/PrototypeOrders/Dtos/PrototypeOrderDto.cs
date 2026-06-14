using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos
{
    public class PrototypeOrderDto
    {
        public int Id { get; set; }
        public string ProductId { get; set; }
        public string Name { get; set; }
        public string? CreatorName { get; set; }
        public string? CreatorEmail { get; set; }
        public string PrototypePurpose { get; set; }
        public string PrototypeDescription { get; set; }
        public string PrototypeType { get; set; }
        public string OrderedBy { get; set; }
    }
}
