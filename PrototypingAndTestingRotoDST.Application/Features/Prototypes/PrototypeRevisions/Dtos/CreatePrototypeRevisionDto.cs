using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Dtos
{
    public class CreatePrototypeRevisionDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        // Opcjonalnie, jeśli chcesz nadpisywać datę z UI; w przeciwnym razie ustawimy UtcNow
        public DateTime? CreatedAt { get; set; }
        public int PrototypeOrderId { get; set; }
    }
}
