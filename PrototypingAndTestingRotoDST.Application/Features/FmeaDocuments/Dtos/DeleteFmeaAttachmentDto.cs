using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Dtos
{
    public class DeleteFmeaAttachmentDto
    {
        public int FmeaAttachmentId { get; set; }
        public int TestOrderId { get; set; }
    }
}
