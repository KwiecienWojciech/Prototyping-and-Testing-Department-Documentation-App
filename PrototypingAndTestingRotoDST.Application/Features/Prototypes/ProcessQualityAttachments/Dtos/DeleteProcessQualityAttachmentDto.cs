using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Dtos
{
    public class DeleteProcessQualityAttachmentDto
    {
        public int ProcessQualityAttachmentId { get; set; }
        public int PrototypeOrderId { get; set; } // niepotrzebny do usunięcia, ale wysyłany z frontu
    }
}
