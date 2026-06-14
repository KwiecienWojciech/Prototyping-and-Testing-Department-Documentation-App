using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Dtos
{
    public class DeletePrototypeRevisionDto
    {
        public int Id { get; set; }
        public int PrototypeOrderId { get; set; }
    }
}
