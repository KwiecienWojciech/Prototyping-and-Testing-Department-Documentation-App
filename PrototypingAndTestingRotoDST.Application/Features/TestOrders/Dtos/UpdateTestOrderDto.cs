using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.ResponsiblePeople.Queries.GetAllResponsiblePeople;
using PrototypingAndTestingRotoDST.Application.SensorData.DTOs;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Dtos;

namespace PrototypingAndTestingRotoDST.Application.TestOrders.DTOs
{
    public class UpdateTestOrderDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Test order name is required")]
        public string Name { get; set; }

        public string? Description { get; set; }
        public string? CreatorName { get; set; }
        public string? CreatorEmail { get; set; }
        [Required(ErrorMessage = "Creator is required")]
        public string? SelectedCreatorId { get; set; }

        public string? CostCenter { get; set; }
        public DateTime? EstimatedEndDate { get; set; }

        [Required(ErrorMessage = "Project is required")]
        public int ProjectId { get; set; }

        public string? TestOrderStatus { get; set; }
        public string? Priority { get; set; }

        public List<AttachmentDto> Attachments { get; set; } = new();
        public List<ObservationDto> Observations { get; set; } = new();
        public List<SensorDataDto> SensorData { get; set; } = new();

        public TestOrderReportSummaryDto? Report { get; set; }
        public List<string>? SelectedUserIds { get; set; } = new();
        public List<RiskDto> Risks { get; set; } = new();

        public List<string>? SelectedOwnerIds { get; set; } = new();
        public string? ProjectName { get; set; }

        public List<FmeaDto> Fmeas { get; set; } = new();
        public List<TestingLearningCardDto> TestingLearningCards { get; set; } = new();
        public int? SelectedPrototypeId { get; set; }  // single-select Prototype w edycji TestOrder


    }
}
