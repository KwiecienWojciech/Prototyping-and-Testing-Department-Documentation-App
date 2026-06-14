using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Risks.Dtos
{
    public class UpdateRiskDto
    {
        public int Id { get; set; }
        public string RiskName { get; set; }
        public string? RiskDescription { get; set; }
        public int? CurrentRpn { get; set; }
        public int? TargetRpn { get; set; }
        public int TestOrderId { get; set; }
    }
}
