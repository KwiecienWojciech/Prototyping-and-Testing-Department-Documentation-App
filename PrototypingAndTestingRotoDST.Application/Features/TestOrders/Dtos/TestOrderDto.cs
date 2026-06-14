using PrototypingAndTestingRotoDST.Application.Features.Owners.Dtos;
using PrototypingAndTestingRotoDST.Application.ResponsiblePeople.Queries.GetAllResponsiblePeople;

namespace PrototypingAndTestingRotoDST.Application.TestOrders.DTOs
{
    public class TestOrderDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? CreatorName { get; set; }
        public string? CreatorEmail { get; set; }
        public string? Priority { get; set; }  // Enum as string
        public string? TestOrderStatus { get; set; }  // Enum as string
        public string? ProjectName { get; set; }

        public DateTime? EstimatedEndDate { get; set; }
        public List<OwnerDto> Owners { get; set; }

    }
}
