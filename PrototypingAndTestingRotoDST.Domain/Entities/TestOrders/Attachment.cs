using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

public class Attachment
{
    public int Id { get; set; }
    public string? Description { get; set; }
    public string FileName { get; set; } = null!;
    public string BlobUri { get; set; } = null!; 
    public DateTime UploadedAt { get; set; }
    public int TestOrderId { get; set; }
    public TestOrder TestOrder { get; set; } = null!;
    public string UploadedBy { get; set; } = null!;
}
