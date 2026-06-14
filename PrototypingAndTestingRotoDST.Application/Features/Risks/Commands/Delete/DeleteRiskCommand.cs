using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Risks.Commands.Delete
{
    public class DeleteRiskCommand : IRequest<Unit>
    {
        public int RiskId { get; set; }
    }
}
