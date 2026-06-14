using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ComponentQualityLinks.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypePhotos.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.TestingCenterAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes.Enums;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos
{
    public class UpdatePrototypeOrderDto
    {
        public int Id { get; set; }
        public string? ProductId { get; set; }
        public string? CreatorName { get; set; }
        public string? CreatorEmail { get; set; }
        //Prototype definition
        [Required(ErrorMessage = "Prototype order name is required")]
        public string? Name { get; set; }
        public string? PrototypePurpose { get; set; }
        public string? PrototypeDescription { get; set; }
        public string? PrototypeType { get; set; }
        public string? OrderedBy { get; set; }
        ////Costs & Approvals
        //public string? EstimatedPrototypeCost { get; set; }
        //public string? CostCenter { get; set; }
        //public string? PrototypeApprovalPerson { get; set; }
        ////Quantity
        //public int? AmountOfPrototypes { get; set; }
        //public DateTime? DesiredPrototypeDeliveryDate { get; set; }
        ////Logistics
        //public string? ResposibleContactPerson { get; set; }
        //public string? SpecialStorageConditions { get; set; }
        ////Technical Details
        //public string? ManufacturingInsruction { get; set; }
        //public string? MaterialSpecification { get; set; }
        //public string? AssemblyInstruction { get; set; }
        //Rest
        public string? AdditionalInfo { get; set; }
        public List<int>? SelectedTestOrderIds { get; set; } = new();
        public List<PrototypeRevision> PrototypeRevisions { get; set; } = new();
        public List<GeneralObservationDto> GeneralObservations { get; set; } = new();
        public List<ManufacturingAttachmentDto> ManufacturingAttachments { get; set; } = new();
        public List<ProcessQualityAttachmentDto> ProcessQualityAttachments { get; set; } = new();
        public List<ProductQualityAttachmentDto> ProductQualityAttachments { get; set; } = new();
        public List<TestingCenterAttachmentDto> TestingCenterAttachments { get; set; } = new();
        public BomAttachmentDto? BomAttachment { get; set; }
        public bool CanAddBom => BomAttachment == null;
        public List<PrototypePhotoDto> Photos { get; set; } = new();
        public List<ComponentQualityLinkDto> ComponentQualityLinks { get; set; } = new();
    }
}