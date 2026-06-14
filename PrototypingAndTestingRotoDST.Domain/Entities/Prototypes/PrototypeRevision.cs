using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Domain.Entities.Prototypes
{
    public class PrototypeRevision
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public int PrototypeOrderId { get; set; }
        public PrototypeOrder PrototypeOrder { get; set; } = null!;
    }
}
