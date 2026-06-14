using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypePhotos.Dtos
{
    public class PrototypePhotoDto
    {
        public int Id { get; set; }
        public int PrototypeOrderId { get; set; }
        public string FileName { get; set; } = default!;
        public string BlobUri { get; set; } = default!;
        public string ContentType { get; set; } = default!;
        public string? ThumbnailUri { get; set; }   // <-- NOWE POLE
        public long SizeBytes { get; set; }
        public string UploadedAtUtc { get; set; } = default!; // ISO 8601 string
    }
}
