using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ComponentQualityLinks.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ComponentQualityLinks.Commands.Create
{
    public class ComponentQualityLinkCommandHandler
    : IRequestHandler<ComponentQualityLinkCommand, ComponentQualityLinkDto>
    {
        private readonly IComponentQualityLinkService _service;
        private readonly IMapper _mapper;

        public ComponentQualityLinkCommandHandler(IComponentQualityLinkService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public async Task<ComponentQualityLinkDto> Handle(ComponentQualityLinkCommand request, CancellationToken ct)
        {
            // Map Command -> Entity
            var entity = _mapper.Map<ComponentQualityLink>(request); // // keep mapping in Application

            // Persist
            entity = await _service.CreateAsync(entity, ct);

            // Map Entity -> DTO
            return _mapper.Map<ComponentQualityLinkDto>(entity);
        }
    }
}
