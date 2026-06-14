using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Domain.Entities.TestOrders
{
    public class Risk
    {
        public int Id { get; set; }
        public string RiskName { get; set; } = string.Empty;
        public string RiskDescription { get; set; } = string.Empty;
        public int? CurrentRpn { get; set; }
        public int? TargetRpn { get; set; }

        public int TestOrderId { get; set; }
        public TestOrder TestOrder { get; set; } = null!;
    }


}
