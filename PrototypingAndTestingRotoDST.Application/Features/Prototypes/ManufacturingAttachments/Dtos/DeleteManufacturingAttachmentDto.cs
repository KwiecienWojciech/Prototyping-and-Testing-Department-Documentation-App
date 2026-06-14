using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Dtos
{
    public class DeleteManufacturingAttachmentDto
    {
        public int ManufacturingAttachmentId { get; set; }
        public int PrototypeOrderId { get; set; } // niepotrzebny do usunięcia, ale wysyłany z frontu
    }
}
