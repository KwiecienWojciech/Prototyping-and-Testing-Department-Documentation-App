using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.FMEA.Dtos
{
    public class DeleteFmeaDto
    {
        public int FmeaId { get; set; }
        public int TestOrderId { get; set; }
    }
}
