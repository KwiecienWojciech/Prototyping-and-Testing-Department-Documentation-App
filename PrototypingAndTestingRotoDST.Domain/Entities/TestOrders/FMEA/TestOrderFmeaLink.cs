using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA
{
    public class TestOrderFmeaLink
    {
        public int Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public string? Description { get; set; }

        public int FmeaId { get; set; }
        public Fmea Fmea { get; set; } = null!;
    }

}
