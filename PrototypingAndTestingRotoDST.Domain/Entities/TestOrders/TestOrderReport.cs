using System;

namespace PrototypingAndTestingRotoDST.Domain.Entities.TestOrders
{
    public class TestOrderReport
    {
        public int Id { get; set; }

        public int TestOrderId { get; set; }
        public TestOrder TestOrder { get; set; }

        public string Name { get; set; } = null!;
        public string BlobPath { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
