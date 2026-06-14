using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.TestingCenterAttachments.Commands.Delete
{
    public class DeleteTestingCenterAttachmentCommand : IRequest<Unit>
    {
        public int TestingCenterAttachmentId { get; set; }
        public string? DeletedBy { get; set; }
    }
}
