using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.TestOrders.Dtos;
using PrototypingAndTestingRotoDST.Application.ResponsiblePeople.Queries.GetAllResponsiblePeople;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;
using PrototypingAndTestingRotoDST.Domain.Enums;

namespace PrototypingAndTestingRotoDST.Application.TestOrders.Mappings
{
    public class TestOrderProfile : Profile
    {
        public TestOrderProfile()
        {
            CreateMap<TestOrder, TestOrderDto>()
                .ForMember(dest => dest.ProjectName, opt => opt.MapFrom(src => src.Project.Name))
                .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority.ToString()))
                .ForMember(dest => dest.TestOrderStatus, opt => opt.MapFrom(src => src.TestOrderStatus.ToString()))
                .ForMember(dest => dest.Owners, opt => opt.MapFrom(src => src.TestOrderOwners.Select(link => link.Owner)));

            // TestOrder => TestOrderDetailsDto
            CreateMap<TestOrder, TestOrderDetailsDto>()
                .ForMember(dest => dest.ProjectName, opt => opt.MapFrom(src => src.Project.Name))
                .ForMember(dest => dest.ProjectCostCenter, opt => opt.MapFrom(src => src.Project.CostCenter))
                .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority.ToString()))
                .ForMember(dest => dest.TestOrderStatus, opt => opt.MapFrom(src => src.TestOrderStatus.ToString()))
                .ForMember(dest => dest.Attachments, opt => opt.MapFrom(src => src.Attachments))
                .ForMember(dest => dest.Observations, opt => opt.MapFrom(src => src.Observations))
                .ForMember(dest => dest.Report, opt => opt.MapFrom(src => src.Report))
                .ForMember(dest => dest.Risks, opt => opt.MapFrom(src => src.Risks))
                .ForMember(dest => dest.Owners, opt => opt.MapFrom(src =>
                    src.TestOrderOwners.Select(link => link.Owner)))
                .ForMember(dest => dest.Fmeas, opt => opt.MapFrom(src => src.Fmeas))
                .ForMember(dest => dest.TestingLearningCards, opt => opt.MapFrom(src => src.TestingLearningCards));


            // CreateTestOrderDto => TestOrder
            CreateMap<CreateTestOrderDto, TestOrder>()
                .ForMember(dest => dest.CreatorName, opt => opt.Ignore())
                .ForMember(dest => dest.CreatorEmail, opt => opt.Ignore())
                .ForMember(dest => dest.Priority, opt => opt.Ignore())
                .ForMember(dest => dest.TestOrderStatus, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Project, opt => opt.Ignore());

            CreateMap<TestOrder, UpdateTestOrderDto>()
                .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority.ToString()))
                .ForMember(dest => dest.TestOrderStatus, opt => opt.MapFrom(src => src.TestOrderStatus.ToString()))
                .ForMember(dest => dest.ProjectId, opt => opt.MapFrom(src => src.ProjectId))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.EstimatedEndDate, opt => opt.MapFrom(src => src.EstimatedEndDate))
                .ForMember(dest => dest.CreatorName, opt => opt.MapFrom(src => src.CreatorName))
                .ForMember(dest => dest.CreatorEmail, opt => opt.MapFrom(src => src.CreatorEmail))
                .ForMember(dest => dest.Report, opt => opt.MapFrom(src => src.Report))
                .ForMember(dest => dest.Risks, opt => opt.MapFrom(src => src.Risks))
                .ForMember(dest => dest.Fmeas, opt => opt.MapFrom(src => src.Fmeas))
                .ForMember(dest => dest.TestingLearningCards, opt => opt.MapFrom(src => src.TestingLearningCards));

            // UpdateTestOrderDto => TestOrder
            CreateMap<UpdateTestOrderDto, TestOrder>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CreatorName, opt => opt.Ignore())
                .ForMember(dest => dest.CreatorEmail, opt => opt.Ignore())
                .ForMember(dest => dest.TestOrderStatus, opt => opt.Ignore())
                .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => Enum.Parse<Priority>(src.Priority)))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.EstimatedEndDate, opt => opt.MapFrom(src => src.EstimatedEndDate))
                .ForMember(dest => dest.Risks, opt => opt.Ignore())
                .ForMember(dest => dest.TestingLearningCards, opt => opt.Ignore());


            // TestOrderDetailsDto => UpdateTestOrderDto
            CreateMap<TestOrderDetailsDto, UpdateTestOrderDto>()
                .ForMember(dest => dest.Observations, opt => opt.MapFrom(src => src.Observations))
                .ForMember(dest => dest.TestingLearningCards, opt => opt.MapFrom(src => src.TestingLearningCards))
                .ForMember(dest => dest.Report, opt => opt.MapFrom(src => src.Report));

            // Observation => ObservationDto
            CreateMap<Observation, ObservationDto>()
                .ForMember(dest => dest.Attachments, opt => opt.MapFrom(src => src.ObservationAttachments));

            CreateMap<Fmea, FmeaDto>()
                .ForMember(dest => dest.Attachments, opt => opt.MapFrom(src => src.Attachments))
                .ForMember(dest => dest.Links, opt => opt.MapFrom(src => src.Links));

            // TestOrderReport => TestOrderReportSummaryDto
            CreateMap<TestOrderReport, TestOrderReportSummaryDto>();

            // ResponsiblePerson => ResponsiblePersonDto
            CreateMap<ResponsiblePerson, ResponsiblePersonDto>();


        }
    }
}
