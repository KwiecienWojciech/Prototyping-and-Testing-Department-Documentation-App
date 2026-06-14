using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Risks.Commands.Update
{
    public class UpdateRiskCommand : IRequest<RiskDto>
    {
        public int Id { get; set; }
        public string RiskName { get; set; }
        public string? RiskDescription { get; set; }
        public int? CurrentRpn { get; set; }
        public int? TargetRpn { get; set; }
    }


}
