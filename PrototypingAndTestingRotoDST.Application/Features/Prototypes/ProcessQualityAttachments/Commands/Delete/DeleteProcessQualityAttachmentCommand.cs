using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Commands.Delete
{
    public class DeleteProcessQualityAttachmentCommand : IRequest<Unit>
    {
        public int ProcessQualityAttachmentId { get; set; }
        public string? DeletedBy { get; set; }
    }
}
