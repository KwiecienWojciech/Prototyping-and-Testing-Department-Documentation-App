using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Domain.Entities.Prototypes
{
    public class PrototypePhoto
    {
        public int Id { get; set; }                 // int PK
        public int PrototypeOrderId { get; set; }   // FK -> PrototypeOrder (int)

        public string FileName { get; set; } = default!;
        public string BlobUri { get; set; } = default!;     // full blob URI from UploadAsync(...)
        public string? ThumbnailUri { get; set; }   // <-- NOWE POLE
        public string ContentType { get; set; } = default!;
        public long SizeBytes { get; set; }
        public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;

        public PrototypeOrder PrototypeOrder { get; set; } = default!;
    }
}
