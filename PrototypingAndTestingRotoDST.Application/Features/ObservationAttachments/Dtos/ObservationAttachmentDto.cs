using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos
{
    public class ObservationAttachmentDto
    {
        public int Id { get; set; }
        public string FileName { get; set; } = null!;
        public string BlobUri { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
    }
}
