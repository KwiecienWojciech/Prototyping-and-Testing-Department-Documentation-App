using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Commands.Delete
{
    public class DeleteManufacturingAttachmentCommand : IRequest<Unit>
    {
        public int ManufacturingAttachmentId { get; set; }
        public string? DeletedBy { get; set; }
    }
}
