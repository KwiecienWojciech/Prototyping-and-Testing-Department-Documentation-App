using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ComponentQualityLinks.Commands.Create;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ComponentQualityLinks.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.Mappings
{
    public class ComponentQualityMappingProfile : Profile
    {
        public ComponentQualityMappingProfile()
        {
            // Entity -> DTO
            CreateMap<ComponentQualityLink, ComponentQualityLinkDto>();

            // Command -> Entity  (TEGO brakowało)
            CreateMap<ComponentQualityLinkCommand, ComponentQualityLink>();

            // (opcjonalne) jeśli nie używasz CreateComponentQualityLinkDto — usuń tę linię:
            // CreateMap<CreateComponentQualityLinkDto, ComponentQualityLinkDto>();
        }
    }
}
