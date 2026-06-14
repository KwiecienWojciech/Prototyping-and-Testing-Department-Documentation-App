using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Services;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Application.Features.Risks.Commands.Delete
{
    public class DeleteRiskCommandHandler : IRequestHandler<DeleteRiskCommand, Unit>
    {
        private readonly IRiskService _riskService;

        public DeleteRiskCommandHandler(IRiskService riskService)
        {
            _riskService = riskService;
        }

        public async Task<Unit> Handle(DeleteRiskCommand request, CancellationToken cancellationToken)
        {
            await _riskService.DeleteRiskAsync(request.RiskId, cancellationToken);
            return Unit.Value;
        }
    }

}
