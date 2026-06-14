namespace PrototypingAndTestingRotoDST.Application.Features.Risks.Dtos
{
    public class RiskDto
    {
        public int Id { get; set; }
        public string RiskName { get; set; } = string.Empty;
        public string RiskDescription { get; set; } = string.Empty;
        public int? CurrentRpn { get; set; }
        public int? TargetRpn { get; set; }

        public int TestOrderId { get; set; } 
    }
}
