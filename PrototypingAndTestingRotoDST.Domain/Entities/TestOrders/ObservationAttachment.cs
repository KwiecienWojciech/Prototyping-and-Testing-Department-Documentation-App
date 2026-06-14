using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Domain.Entities.TestOrders
{
    public class ObservationAttachment
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        public string FileName { get; set; } = null!;
        public string BlobUri { get; set; } = null!;
        public DateTime UploadedAt { get; set; }
        public int ObservationId { get; set; }
        public Observation Observation { get; set; } = null!;
    }
}
