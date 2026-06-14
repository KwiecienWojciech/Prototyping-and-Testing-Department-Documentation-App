using System;
using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.ValidationAssignment.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes.Enums;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.Mappings
{
    public class PrototypeOrdersProfile : Profile
    {
        public PrototypeOrdersProfile()
        {
            // Lista
            CreateMap<PrototypeOrder, PrototypeOrderDto>()
                .ForMember(d => d.PrototypeType, o => o.MapFrom(s => s.PrototypeType.ToString()));

            // Szczegóły
            CreateMap<PrototypeRevision, PrototypeRevisionDto>();

            CreateMap<PrototypeOrder, PrototypeOrderDetailsDto>()
                .ForMember(d => d.PrototypeRevisions, o => o.MapFrom(s => s.PrototypeRevisions))
                .ForMember(d => d.GeneralObservations, o => o.MapFrom(s => s.GeneralObservations))
                .ForMember(d => d.ManufacturingAttachments, o => o.MapFrom(s => s.ManufacturingAttachments))
                .ForMember(d => d.BomAttachment, o => o.MapFrom(s => s.BomAttachment))
                .ForMember(d => d.Photos, o => o.MapFrom(s => s.Photos))
                .ForMember(d => d.ComponentQualityLinks, o => o.MapFrom(s => s.ComponentQualityLinks));

            // Encja → Update DTO
            CreateMap<PrototypeOrder, UpdatePrototypeOrderDto>()
                .ForMember(d => d.PrototypeType, o => o.MapFrom(s => s.PrototypeType.ToString()))
                .ForMember(d => d.PrototypeRevisions, o => o.MapFrom(s => s.PrototypeRevisions))
                .ForMember(d => d.GeneralObservations, o => o.MapFrom(s => s.GeneralObservations))
                .ForMember(d => d.BomAttachment, o => o.MapFrom(s => s.BomAttachment))
                .ForMember(d => d.ComponentQualityLinks, o => o.MapFrom(s => s.ComponentQualityLinks));

            // Update DTO → Encja
            CreateMap<UpdatePrototypeOrderDto, PrototypeOrder>()
                .ForMember(d => d.PrototypeType, o => o.MapFrom(s => TryParsePrototypeType(s.PrototypeType)))
                .ForMember(d => d.PrototypeRevisions, o => o.Ignore()) // upsert osobno
                .ForMember(d => d.GeneralObservations, o => o.Ignore());

            // Details DTO → Update DTO
            CreateMap<PrototypeOrderDetailsDto, UpdatePrototypeOrderDto>();

            // Observation => ObservationDto
            CreateMap<PrototypeGeneralObservation, GeneralObservationDto>()
                .ForMember(dest => dest.Attachments, opt => opt.MapFrom(src => src.Attachments));

            CreateMap<TestOrder, TestOrderForPrototypeDetailsDto>()
                .ForMember(d => d.ProjectName, o => o.MapFrom(s => s.Project != null ? s.Project.Name : null))
                .ForMember(d => d.ProjectCostCenter, o => o.MapFrom(s => s.Project != null ? s.Project.CostCenter : null))
                .ForMember(d => d.Priority, o => o.MapFrom(s => s.Priority.HasValue ? s.Priority.ToString() : null))
                .ForMember(d => d.TestOrderStatus, o => o.MapFrom(s => s.TestOrderStatus.HasValue ? s.TestOrderStatus.ToString() : null));

            CreateMap<TestOrder, TestOrderLookupDto>();
            CreateMap<TestOrder, TestOrderAssignedDto>();
        }

        private static PrototypeType TryParsePrototypeType(string? input)
            => Enum.TryParse<PrototypeType>(input, out var parsed) ? parsed : PrototypeType.Concept;
    }
}
