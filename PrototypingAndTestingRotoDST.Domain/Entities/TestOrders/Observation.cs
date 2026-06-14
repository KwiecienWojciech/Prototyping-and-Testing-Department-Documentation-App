using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Domain.Entities.TestOrders
{
    public class Observation
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int TestOrderId { get; set; }                     
        public TestOrder TestOrder { get; set; } = null!;
        public List<ObservationAttachment> ObservationAttachments { get; set; } = new();
    }
}
