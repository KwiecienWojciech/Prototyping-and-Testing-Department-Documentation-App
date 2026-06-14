using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Commands.CreateTestingLaerningCard;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Dtos;

public class TestingLearningCardProfile : Profile
{
    public TestingLearningCardProfile()
    {
        CreateMap<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard, TestingLearningCardDto>()
            .ForMember(dest => dest.PrototypeOrderName,
                opt => opt.MapFrom(src => src.PrototypeOrder != null ? src.PrototypeOrder.Name : null));

        CreateMap<UpdateTestingLearningCardDto, PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard>();

    }
}
