using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Commands.Delete
{
    public class DeleteProductQualityAttachmentCommand : IRequest<Unit>
    {
        public int ProductQualityAttachmentId { get; set; }
        public string? DeletedBy { get; set; }
    }
}
