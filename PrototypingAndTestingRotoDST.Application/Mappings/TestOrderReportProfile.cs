using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.GenerateReport.DTOs;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

public class TestOrderReportProfile : Profile
{
    public TestOrderReportProfile()
    {
        CreateMap<TestOrder, TestOrderReportDto>()
            .ForMember(dest => dest.ProjectName, opt => opt.MapFrom(src => src.Project!.Name))
            .ForMember(dest => dest.Observations, opt => opt.MapFrom(src => src.Observations));

        CreateMap<Observation, ObservationForReportDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));
    }
}
