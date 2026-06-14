using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.Mappings
{
    public class PrototypeManufacturingAttachmentProfile : Profile
    {
        public PrototypeManufacturingAttachmentProfile()
        {
            CreateMap<ManufacturingAttachment, ManufacturingAttachmentDto>();
        }
    }
}
