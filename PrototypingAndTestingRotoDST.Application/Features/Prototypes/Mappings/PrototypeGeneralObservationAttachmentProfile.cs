// Application/Common/Mappings/PrototypeGeneralObservationAttachmentProfile.cs
using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservationAttachments.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Common.Mappings
{
    public class PrototypeGeneralObservationAttachmentProfile : Profile
    {
        public PrototypeGeneralObservationAttachmentProfile()
        {
            // Entity -> DTO
            CreateMap<PrototypeGeneralObservationAttachment, PrototypeGeneralObservationAttachmentDto>();

            // DTO -> Entity (if needed)
            CreateMap<PrototypeGeneralObservationAttachmentDto, PrototypeGeneralObservationAttachment>();
        }
    }
}
