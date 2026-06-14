using System.ComponentModel.DataAnnotations;

namespace PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos
{
    public class CreateObservationDto
    {
        public int TestOrderId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }
    }
}
