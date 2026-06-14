using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Dtos
{
    public class DeleteProductQualityAttachmentDto
    {
        public int ProductQualityAttachmentId { get; set; }
        public int PrototypeOrderId { get; set; } // niepotrzebny do usunięcia, ale wysyłany z frontu
    }
}
