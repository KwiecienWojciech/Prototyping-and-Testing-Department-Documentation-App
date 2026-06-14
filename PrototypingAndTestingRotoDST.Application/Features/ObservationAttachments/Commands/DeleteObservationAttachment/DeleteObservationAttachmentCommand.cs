using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Commands.DeleteObservationAttachment
{
    public class DeleteObservationAttachmentCommand : IRequest<Unit>
    {
        public int ObservationAttachmentId { get; set; }
    }
}
