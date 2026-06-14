using System;
using System.Collections.Generic;

namespace PrototypingAndTestingRotoDST.Application.Features.GenerateReport.DTOs
{
    public class TestOrderReportDto
    {
        public int Id { get; set; }

        public string? Name { get; set; }
        public string? CreatorName { get; set; }
        public string? CreatorEmail { get; set; }

        public string? CostCenter { get; set; }
        public string? InspectionCharacteristic { get; set; }
        public string? Links { get; set; }
        public string? Target { get; set; }
        public string? GoodPartCondition { get; set; }
        public string? Method { get; set; }
        public string? Why { get; set; }
        public string? TestObject { get; set; }
        public string? WhatAboutMaterial { get; set; }

        public DateTime? EstimatedEndDate { get; set; }
        public string? EstimatedResources { get; set; }
        public string? UsedResources { get; set; }

        public List<string> ResponsiblePersonNames { get; set; } = new();

        public string? ProjectName { get; set; }

        public List<ObservationForReportDto> Observations { get; set; } = new();
    }
}
