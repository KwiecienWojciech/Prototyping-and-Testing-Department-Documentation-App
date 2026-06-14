using PrototypingAndTestingRotoDST.Application.Features.Risks.Commands.Create;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces.Services
{
    public interface IRiskService
    {
        Task<RiskDto> CreateRiskAsync(CreateRiskCommand request, CancellationToken cancellationToken);
        Task DeleteRiskAsync(int riskId, CancellationToken cancellationToken);
        Task<RiskDto> UpdateRiskAsync(UpdateRiskDto dto);
    }
}
