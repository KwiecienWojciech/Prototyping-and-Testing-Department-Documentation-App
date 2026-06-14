using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Commands.DeleteFmeaAttachment
{
    public class DeleteFmeaAttachmentCommand : IRequest<Unit>
    {
        public int FmeaAttachmentId { get; set; }
    }
}
