using System.ComponentModel.DataAnnotations;

namespace PrototypingAndTestingRotoDST.Application.TestOrders.DTOs
{
    public class CreateTestOrderDto
    {
        //[Required(ErrorMessage = "Test order name is required")]
        public string? Name { get; set; }

        //[Required(ErrorMessage = "Project is required")]
        public int ProjectId { get; set; }

        public DateTime? EstimatedEndDate { get; set; }

        public string? Description { get; set; }


    }
}
