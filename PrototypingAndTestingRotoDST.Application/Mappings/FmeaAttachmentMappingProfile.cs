using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;

namespace PrototypingAndTestingRotoDST.Application.Mappings
{
    public class FmeaAttachmentMappingProfile : Profile
    {
        public FmeaAttachmentMappingProfile()
        {
            CreateMap<TestOrderFmeaAttachment, FmeaAttachmentDto>();
            CreateMap<FmeaAttachmentDto, TestOrderFmeaAttachment>();
        }
    }
}
