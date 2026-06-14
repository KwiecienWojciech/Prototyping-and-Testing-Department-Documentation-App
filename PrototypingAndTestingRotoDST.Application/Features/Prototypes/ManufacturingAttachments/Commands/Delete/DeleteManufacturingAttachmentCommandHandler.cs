using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Attachments.Commands.DeleteAttachment;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Commands.Delete
{
    public class DeleteManufacturingAttachmentCommandHandler : IRequestHandler<DeleteManufacturingAttachmentCommand, Unit>
    {
        private readonly IPrototypeManufacturingAttachmentsService _manufacturingAttachmentService;

        public DeleteManufacturingAttachmentCommandHandler(IPrototypeManufacturingAttachmentsService manufacturingAttachmentService)
        {
            _manufacturingAttachmentService = manufacturingAttachmentService;
        }

        public async Task<Unit> Handle(DeleteManufacturingAttachmentCommand request, CancellationToken cancellationToken)
        {
            await _manufacturingAttachmentService.DeleteAttachmentAsync(request.ManufacturingAttachmentId, request.DeletedBy ?? "Unknown", cancellationToken);
            return Unit.Value;
        }
    }
}
