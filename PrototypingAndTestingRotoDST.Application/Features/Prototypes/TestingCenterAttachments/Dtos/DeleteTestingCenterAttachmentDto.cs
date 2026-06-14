using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.TestingCenterAttachments.Dtos
{
    public class DeleteTestingCenterAttachmentDto
    {
        public int TestingCenterAttachmentId { get; set; }
        public int PrototypeOrderId { get; set; } // niepotrzebny do usunięcia, ale wysyłany z frontu
    }
}
