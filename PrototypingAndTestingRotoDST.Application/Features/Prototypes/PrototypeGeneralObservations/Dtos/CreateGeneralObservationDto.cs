using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Dtos
{
    public class CreateGeneralObservationDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Observation { get; set; }
        public int PrototypeOrderId { get; set; }
    }
}
