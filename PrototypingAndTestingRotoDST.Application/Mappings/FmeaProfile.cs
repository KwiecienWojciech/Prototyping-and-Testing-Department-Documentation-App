using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Commands.CreateFmea;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;

namespace PrototypingAndTestingRotoDST.Application.Mappings
{
    public class FmeaProfile : Profile
    {
        public FmeaProfile()
        {
            CreateMap<Fmea, FmeaDto>()
                .ForMember(dest => dest.Attachments, opt => opt.MapFrom(src => src.Attachments))
                .ForMember(dest => dest.Links, opt => opt.MapFrom(src => src.Links));

            CreateMap<TestOrderFmeaAttachment, FmeaAttachmentDto>();

            // DTO => Command
            CreateMap<CreateFmeaDto, CreateFmeaCommand>();

            // Command => Entity
            CreateMap<CreateFmeaCommand, Fmea>();
        }

    }
}
