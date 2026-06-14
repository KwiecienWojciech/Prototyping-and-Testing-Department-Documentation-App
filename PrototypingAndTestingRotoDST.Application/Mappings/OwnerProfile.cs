using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.Owners.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;         
namespace PrototypingAndTestingRotoDST.Application.Owners.Mappings
{
    public class OwnerProfile : Profile
    {
        public OwnerProfile()
        {
            CreateMap<Owner, OwnerDto>();
        }
    }
}
