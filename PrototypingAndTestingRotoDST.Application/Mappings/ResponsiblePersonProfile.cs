using AutoMapper;
using PrototypingAndTestingRotoDST.Application.ResponsiblePeople.Queries.GetAllResponsiblePeople;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Application.ResponsiblePeople.Mappings
{
    public class ResponsiblePersonProfile : Profile
    {
        public ResponsiblePersonProfile()
        {
            CreateMap<ResponsiblePerson, ResponsiblePersonDto>();
        }
    }
}
