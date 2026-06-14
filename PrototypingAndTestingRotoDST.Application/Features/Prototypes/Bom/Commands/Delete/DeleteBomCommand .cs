using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Commands.Delete
{
    public class DeleteBomCommand : IRequest<Unit>
    {
        public int PrototypeOrderId { get; set; }
        public string? DeletedBy { get; set; }
    }
}
