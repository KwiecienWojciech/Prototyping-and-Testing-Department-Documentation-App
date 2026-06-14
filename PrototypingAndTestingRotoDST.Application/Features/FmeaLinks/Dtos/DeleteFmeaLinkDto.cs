using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.FmeaLinks.Dtos
{
    public class DeleteFmeaLinkDto
    {
        public int FmeaAttachmentId { get; set; }
        public int TestOrderId { get; set; }
    }
}
