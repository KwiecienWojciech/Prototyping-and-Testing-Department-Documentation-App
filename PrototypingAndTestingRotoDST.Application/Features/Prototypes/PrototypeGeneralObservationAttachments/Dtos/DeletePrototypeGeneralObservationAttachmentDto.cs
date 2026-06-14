using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservationAttachments.Dtos
{
    public class DeletePrototypeGeneralObservationAttachmentDto
    {
        public int PrototypeGeneralObservationAttachmentId { get; set; }
        public int PrototypeOrderId { get; set; }
    }
}
