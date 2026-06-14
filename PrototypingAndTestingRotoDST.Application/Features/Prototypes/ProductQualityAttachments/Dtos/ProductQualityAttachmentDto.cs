using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Dtos
{
    public class ProductQualityAttachmentDto
    {
        public int Id { get; set; }
        public string FileName { get; set; } = null!;
        public string BlobUri { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
        public string UploadedBy { get; set; } = null!;
    }
}
