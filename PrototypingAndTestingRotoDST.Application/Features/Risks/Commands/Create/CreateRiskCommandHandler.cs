using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Services;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Commands.Create;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Risks.Commands.Create
{
    public class CreateRiskCommandHandler : IRequestHandler<CreateRiskCommand, RiskDto>
    {
        private readonly IRiskService _riskService;

        public CreateRiskCommandHandler(IRiskService riskService)
        {
            _riskService = riskService;
        }

        public async Task<RiskDto> Handle(CreateRiskCommand request, CancellationToken cancellationToken)
        {
            return await _riskService.CreateRiskAsync(request, cancellationToken);
        }
    }
}
