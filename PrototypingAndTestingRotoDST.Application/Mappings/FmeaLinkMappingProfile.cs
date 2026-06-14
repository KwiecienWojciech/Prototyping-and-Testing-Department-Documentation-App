using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.FmeaLinks.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;

namespace PrototypingAndTestingRotoDST.Application.Mappings
{
    public class FmeaLinkMappingProfile : Profile
    {
        public FmeaLinkMappingProfile()
        {
            CreateMap<TestOrderFmeaLink, FmeaLinkDto>();
            CreateMap<FmeaLinkDto, TestOrderFmeaLink>();
        }
    }
}

