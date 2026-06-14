using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Commands;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Commands.Create;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Application.Features.Risks.Mappings
{
    public class RiskProfile : Profile
    {
        public RiskProfile()
        {
            CreateMap<Risk, RiskDto>();
                


            CreateMap<CreateRiskDto, CreateRiskCommand>();
            CreateMap<CreateRiskCommand, Risk>();

            
            
        }
    }
}
