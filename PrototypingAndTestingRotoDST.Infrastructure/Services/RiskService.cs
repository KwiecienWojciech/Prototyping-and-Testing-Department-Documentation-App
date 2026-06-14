using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Services;
using PrototypingAndTestingRotoDST.Application.Exceptions;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Commands.Create;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services
{
    public class RiskService : IRiskService
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public RiskService(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<RiskDto> CreateRiskAsync(CreateRiskCommand request, CancellationToken cancellationToken)
        {
            var risk = new Risk
            {
                RiskName = request.RiskName,
                RiskDescription = request.RiskDescription,
                CurrentRpn = request.CurrentRpn,
                TargetRpn = request.TargetRpn,
                TestOrderId = request.TestOrderId
            };

            _context.Risks.Add(risk);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<RiskDto>(risk);
        }

        public async Task DeleteRiskAsync(int riskId, CancellationToken cancellationToken)
        {
            var risk = await _context.Risks.FirstOrDefaultAsync(r => r.Id == riskId, cancellationToken);
            if (risk != null)
            {
                _context.Risks.Remove(risk);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
        public async Task<RiskDto> UpdateRiskAsync(UpdateRiskDto dto)
        {
            var entity = await _context.Risks.FindAsync(dto.Id);
            if (entity == null)
                throw new NotFoundException(nameof(Risk), dto.Id);

            entity.RiskName = dto.RiskName;
            entity.RiskDescription = dto.RiskDescription;
            entity.CurrentRpn = dto.CurrentRpn;
            entity.TargetRpn = dto.TargetRpn;

            await _context.SaveChangesAsync(CancellationToken.None);

            return _mapper.Map<RiskDto>(entity);
        }
    }
}
