using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Commands.CreateRevision;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.Mappings
{
    public class PrototypeRevisionProfile : Profile
    {
       public PrototypeRevisionProfile()
        {
            // Encja -> DTO (pojedyncza rewizja)
            CreateMap<Domain.Entities.Prototypes.PrototypeRevision, PrototypeRevisionDto>();

            // DTO -> Encja (pojedyncza rewizja)
            CreateMap<PrototypeRevisionDto, Domain.Entities.Prototypes.PrototypeRevision>();

            CreateMap<CreatePrototypeRevisionDto, CreatePrototypeRevisionCommand>();

        }
    }
}
