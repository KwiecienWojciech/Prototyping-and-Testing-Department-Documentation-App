using System.ComponentModel.DataAnnotations;

namespace PrototypingAndTestingRotoDST.Domain.Entities.TestOrders
{
    public class Project
    {
        public int Id { get; set; }

        public string Name { get; set; } = default!;
        public string CostCenter { get; set; } = default!;

        public ICollection<TestOrder> TestOrders { get; set; } = new List<TestOrder>();
    }
}
