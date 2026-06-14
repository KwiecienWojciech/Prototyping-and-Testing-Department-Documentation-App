using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Mappings
{
    public class ObservationAttachmentProfile : Profile
    {
        public ObservationAttachmentProfile()
        {
            CreateMap<ObservationAttachment, ObservationAttachmentDto>();
            CreateMap<ObservationAttachmentDto, ObservationAttachment>();
        }
    }
}
