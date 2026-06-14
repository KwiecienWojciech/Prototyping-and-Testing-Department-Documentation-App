using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypePhotos.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Features.PrototypePhotos.Mappings
{
    public class PrototypePhotosProfile : Profile
    {
        public PrototypePhotosProfile()
        {
            // Entity → DTO
            CreateMap<PrototypePhoto, PrototypePhotoDto>()
                .ForMember(d => d.UploadedAtUtc, o => o.MapFrom(s => s.UploadedAtUtc.ToString("o")));

            // DTO → Entity (np. w testach, rzadziej w runtime)
            CreateMap<PrototypePhotoDto, PrototypePhoto>()
                .ForMember(d => d.UploadedAtUtc, o => o.MapFrom(s =>
                    string.IsNullOrEmpty(s.UploadedAtUtc)
                        ? DateTime.UtcNow
                        : DateTime.Parse(s.UploadedAtUtc)));
        }
    }
}
