using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ComponentQualityLinks.Dtos
{
    public class ComponentQualityLinkDto
    {
        public int Id { get; set; } 
        public string Description { get; set; }
        public string Url { get; set; }
        public int PrototypeOrderId { get; set; }
    }
}
