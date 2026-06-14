using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Domain.Entities.TestOrders
{
    public class TestOrderOwner
    {
        public int TestOrderId { get; set; }
        public TestOrder TestOrder { get; set; }

        public int OwnerId { get; set; }
        public Owner Owner { get; set; }
    }

}
