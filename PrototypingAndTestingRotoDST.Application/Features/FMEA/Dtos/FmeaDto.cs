using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.FmeaLinks.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.FMEA.Dtos
{
    public class FmeaDto
    {
        public int Id { get; set; } 
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int TestOrderId { get; set; }
        public List<FmeaAttachmentDto> Attachments { get; set; }
        public List<FmeaLinkDto> Links { get; set; }
    }
}
