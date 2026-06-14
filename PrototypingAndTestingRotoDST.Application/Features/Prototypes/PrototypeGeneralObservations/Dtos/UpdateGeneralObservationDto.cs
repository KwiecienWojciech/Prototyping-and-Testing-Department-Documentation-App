using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Dtos
{
    public class UpdateGeneralObservationDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Observation { get; set; }
    }
}
