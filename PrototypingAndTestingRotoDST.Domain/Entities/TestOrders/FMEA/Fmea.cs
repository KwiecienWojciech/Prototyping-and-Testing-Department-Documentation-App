using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA
{
    public class Fmea
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int TestOrderId { get; set; }
        public TestOrder? TestOrder { get; set; } 
        public ICollection<TestOrderFmeaAttachment> Attachments { get; set; } = new List<TestOrderFmeaAttachment>();
        public ICollection<TestOrderFmeaLink> Links { get; set; } = new List<TestOrderFmeaLink>();

    }
}
