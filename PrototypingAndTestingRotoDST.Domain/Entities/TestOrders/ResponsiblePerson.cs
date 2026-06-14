using System.ComponentModel.DataAnnotations;

namespace PrototypingAndTestingRotoDST.Domain.Entities.TestOrders
{
    public class ResponsiblePerson
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;

    }

}
