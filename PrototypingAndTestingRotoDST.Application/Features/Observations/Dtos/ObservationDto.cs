using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos
{
    public class ObservationDto
    {
        public int Id { get; set; }  // ← potrzebne przy edycji/usuwaniu
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int TestOrderId { get; set; }
        public List<ObservationAttachmentDto> Attachments { get; set; } = new();
    }
}

