using System;

namespace PrototypingAndTestingRotoDST.Application.Features.GenerateReport.DTOs
{
    public class ObservationForReportDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
