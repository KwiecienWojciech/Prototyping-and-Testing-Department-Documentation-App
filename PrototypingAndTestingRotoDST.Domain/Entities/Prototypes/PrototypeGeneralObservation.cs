using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Domain.Entities.Prototypes
{
    public class PrototypeGeneralObservation
    {
        public int Id { get; set; }

        public string? Name { get; set; }              // krótki tytuł
        public string? Observation { get; set; }       // treść obserwacji
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int PrototypeOrderId { get; set; }      // FK
        public PrototypeOrder PrototypeOrder { get; set; } = null!;
        public string CreatorEmail { get; set; } = null!;   // required
        public string CreatorName { get; set; } = null!;    // required, derived from email

        public List<PrototypeGeneralObservationAttachment> Attachments { get; set; } = new();
    }
}
