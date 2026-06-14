using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Domain.Entities.Prototypes
{
    public class BomAttachment
    {
        public int Id { get; set; }
        public int PrototypeOrderId { get; set; }
        public string FileName { get; set; } = null!;
        public string BlobUri { get; set; } = null!;
        public string ContentType { get; set; } = "application/octet-stream";
        public long SizeBytes { get; set; }
        public string UploadedBy { get; set; } = null!;
        public DateTime UploadedAt { get; set; }

        // Navigation
        public PrototypeOrder PrototypeOrder { get; set; } = null!;
    }
}
