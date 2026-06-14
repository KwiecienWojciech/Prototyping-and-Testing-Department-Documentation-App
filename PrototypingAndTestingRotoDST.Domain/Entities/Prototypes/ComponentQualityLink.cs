using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Domain.Entities.Prototypes
{
    public class ComponentQualityLink
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
        public int PrototypeOrderId { get; set; }
        public PrototypeOrder PrototypeOrder { get; set; } = null!;
    }
}
