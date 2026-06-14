using System.ComponentModel.DataAnnotations;

namespace PrototypingAndTestingRotoDST.Domain.Entities.TestOrders
{
    public class Comment
    {
        public int Id { get; set; }
        public string Text { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int TestOrderId { get; set; }
        public TestOrder TestOrder { get; set; } = default!;
    }
}
