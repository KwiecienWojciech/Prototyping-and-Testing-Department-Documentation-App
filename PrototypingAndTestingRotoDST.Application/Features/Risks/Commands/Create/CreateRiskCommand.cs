using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Risks.Commands.Create
{
    public class CreateRiskCommand : IRequest<RiskDto>
    {
        public string RiskName { get; set; } = string.Empty;
        public string RiskDescription { get; set; } = string.Empty;
        public int? CurrentRpn { get; set; }
        public int? TargetRpn { get; set; }

        public int TestOrderId { get; set; }
    }
}
