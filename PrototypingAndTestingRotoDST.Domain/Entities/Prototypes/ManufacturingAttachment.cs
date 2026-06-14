using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Domain.Entities.Prototypes
{
    public class ManufacturingAttachment
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        public string FileName { get; set; } = null!;
        public string BlobUri { get; set; } = null!;
        public DateTime UploadedAt { get; set; }
        public int PrototypeOrderId { get; set; }
        public PrototypeOrder PrototypeOrder { get; set; } = null!;
        public string UploadedBy { get; set; } = null!;
    }
}
