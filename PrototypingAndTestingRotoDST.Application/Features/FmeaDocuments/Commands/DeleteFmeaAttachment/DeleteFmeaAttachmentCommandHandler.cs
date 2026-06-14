using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Commands.DeleteObservationAttachment;

namespace PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Commands.DeleteFmeaAttachment
{
    public class DeleteFmeaAttachmentCommandHandler : IRequestHandler<DeleteFmeaAttachmentCommand, Unit>
    {
        private readonly IFmeaAttachmentService _attachmentService;

        public DeleteFmeaAttachmentCommandHandler(IFmeaAttachmentService attachmentService)
        {
            _attachmentService = attachmentService;
        }

        public async Task<Unit> Handle(DeleteFmeaAttachmentCommand request, CancellationToken cancellationToken)
        {
            await _attachmentService.DeleteAsync(request.FmeaAttachmentId, cancellationToken);
            return Unit.Value;
        }
    }
}
