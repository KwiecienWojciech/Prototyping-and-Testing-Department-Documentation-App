using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Dtos
{
    public class BomAttachmentDto
    {
        public int Id { get; set; }
        public int PrototypeOrderId { get; set; }
        public string FileName { get; set; } = null!;
        public string BlobUri { get; set; } = null!;
        public string ContentType { get; set; } = null!;
        public long SizeBytes { get; set; }
        public string UploadedBy { get; set; } = null!;
        public DateTime UploadedAt { get; set; }
    }
}
