using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Services;
using PrototypingAndTestingRotoDST.Application.Exceptions;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Application.Features.Risks.Commands.Update
{
    public class UpdateRiskCommandHandler : IRequestHandler<UpdateRiskCommand, RiskDto>
    {
        private readonly IRiskService _riskService;

        public UpdateRiskCommandHandler(IRiskService riskService)
        {
            _riskService = riskService;
        }

        public async Task<RiskDto> Handle(UpdateRiskCommand request, CancellationToken cancellationToken)
        {
            var dto = new UpdateRiskDto
            {
                Id = request.Id,
                RiskName = request.RiskName,
                RiskDescription = request.RiskDescription,
                CurrentRpn = request.CurrentRpn,
                TargetRpn = request.TargetRpn
            };

            return await _riskService.UpdateRiskAsync(dto);
        }
    }


}
