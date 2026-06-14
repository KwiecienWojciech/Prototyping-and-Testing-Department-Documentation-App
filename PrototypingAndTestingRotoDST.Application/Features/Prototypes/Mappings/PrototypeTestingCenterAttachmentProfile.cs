using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.TestingCenterAttachments.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.Mappings
{
    public class PrototypeTestingCenterAttachmentProfile : Profile
    {
        public PrototypeTestingCenterAttachmentProfile()
        {
            CreateMap<TestingCenterAttachment, TestingCenterAttachmentDto>();
        }
    }
}
