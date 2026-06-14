using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Items.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Warehouse;

public class ItemProfile : Profile
{
    public ItemProfile()
    {
        CreateMap<Item, ItemDto>();
        CreateMap<CreateItemDto, Item>();
    }
}
