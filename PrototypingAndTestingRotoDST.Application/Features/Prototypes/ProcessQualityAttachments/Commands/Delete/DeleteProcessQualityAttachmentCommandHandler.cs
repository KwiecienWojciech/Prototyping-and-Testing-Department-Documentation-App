using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Commands.Delete;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Commands.Delete
{
    public class DeleteProcessQualityAttachmentCommandHandler : IRequestHandler<DeleteProcessQualityAttachmentCommand, Unit>
    {
        private readonly IPrototypeProcessQualityAttachmentsService _processQualityAttachmentService;

        public DeleteProcessQualityAttachmentCommandHandler(IPrototypeProcessQualityAttachmentsService processQualityAttachmentService)
        {
            _processQualityAttachmentService = processQualityAttachmentService;
        }

        public async Task<Unit> Handle(DeleteProcessQualityAttachmentCommand request, CancellationToken cancellationToken)
        {
            await _processQualityAttachmentService.DeleteAttachmentAsync(request.ProcessQualityAttachmentId, request.DeletedBy ?? "Unknown",  cancellationToken);
            return Unit.Value;
        }
    }
}
