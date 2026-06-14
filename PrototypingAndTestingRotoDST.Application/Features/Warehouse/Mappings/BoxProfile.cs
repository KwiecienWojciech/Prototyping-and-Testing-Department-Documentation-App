using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Items.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Warehouse;

namespace PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Mappings
{
    public class BoxProfile : Profile
    {
        public BoxProfile()
        {
            CreateMap<Box, BoxDto>();
            CreateMap<CreateBoxDto, Box>();

            CreateMap<Box, BoxDetailsDto>();
            CreateMap<BoxItem, BoxItemDto>();
            CreateMap<Item, ItemDto>();
        }
    }
}
