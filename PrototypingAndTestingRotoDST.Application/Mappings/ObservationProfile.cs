using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Observations.Commands;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

public class ObservationProfile : Profile
{
    public ObservationProfile()
    {
        CreateMap<Observation, ObservationDto>()
            .ForMember(dest => dest.Attachments, opt => opt.MapFrom(src => src.ObservationAttachments));

        CreateMap<CreateObservationDto, CreateObservationCommand>();

        CreateMap<ObservationAttachment, ObservationAttachmentDto>();

        CreateMap<UpdateObservationDto, Observation>()
                .ForMember(dest => dest.Name, opt => opt.Condition(src => src.Name != null))
                .ForMember(dest => dest.Description, opt => opt.Condition(src => src.Description != null));

    }
}
