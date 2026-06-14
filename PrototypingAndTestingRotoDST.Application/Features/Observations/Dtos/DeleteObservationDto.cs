using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos
{
    public class DeleteObservationDto
    {
        public int ObservationId { get; set; }
        public int TestOrderId { get; set; }
    }
}
