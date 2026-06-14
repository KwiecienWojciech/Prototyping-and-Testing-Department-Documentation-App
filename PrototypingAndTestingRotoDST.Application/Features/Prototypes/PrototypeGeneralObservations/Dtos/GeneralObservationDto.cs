using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservationAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Dtos
{
    public class GeneralObservationDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Observation { get; set; }
        public DateTime CreatedAt { get; set; }
        public int PrototypeOrderId { get; set; }
        public string CreatorEmail { get; set; } = string.Empty;
        public string CreatorName { get; set; } = string.Empty;
        public List<PrototypeGeneralObservationAttachmentDto> Attachments { get; set; } = new();
    }
}
 