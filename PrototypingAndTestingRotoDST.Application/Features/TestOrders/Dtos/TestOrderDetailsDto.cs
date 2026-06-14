using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;
using PrototypingAndTestingRotoDST.Application.SensorData.DTOs;
using PrototypingAndTestingRotoDST.Application.ResponsiblePeople.Queries.GetAllResponsiblePeople;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Owners.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.TestOrders.Dtos
{
    public class TestOrderDetailsDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? CreatorName { get; set; }
        public string? CreatorEmail { get; set; }

        public DateTime? EstimatedEndDate { get; set; }

        public int ProjectId { get; set; }                   
        public string? ProjectName { get; set; }
        public string? ProjectCostCenter { get; set; }

        public string? Priority { get; set; }
        public string? TestOrderStatus { get; set; }

        public List<AttachmentDto> Attachments { get; set; } = new();
        public List<ObservationDto> Observations { get; set; } = new();
        public List<SensorDataDto> SensorData { get; set; } = new();

        public TestOrderReportSummaryDto? Report { get; set; }

        public List<RiskDto> Risks { get; set; } = new();
        public List<OwnerDto> Owners { get; set; } = new();
        public List<FmeaDto> Fmeas { get; set; } = new();
        public List<TestingLearningCardDto> TestingLearningCards { get; set; } = new();

    }
}
