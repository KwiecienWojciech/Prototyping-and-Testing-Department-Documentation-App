using System;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Dtos
{
    public class PrototypeRevisionDto
    {
        public int Id { get; set; }                // <- needed for delete
        public string? Name { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }    // server sets this
        public int PrototypeOrderId { get; set; }  // optional but useful
    }
}
