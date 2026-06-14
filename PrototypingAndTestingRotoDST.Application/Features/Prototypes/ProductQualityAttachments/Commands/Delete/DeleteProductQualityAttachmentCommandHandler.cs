using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Commands.Delete;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Commands.Delete
{
    public class DeleteProductQualityAttachmentCommandHandler : IRequestHandler<DeleteProductQualityAttachmentCommand, Unit>
    {
        private readonly IPrototypeProductQualityAttachmentsService _productQualityAttachmentService;

        public DeleteProductQualityAttachmentCommandHandler(IPrototypeProductQualityAttachmentsService productQualityAttachmentService)
        {
            _productQualityAttachmentService = productQualityAttachmentService;
        }

        public async Task<Unit> Handle(DeleteProductQualityAttachmentCommand request, CancellationToken cancellationToken)
        {
            await _productQualityAttachmentService.DeleteAttachmentAsync(request.ProductQualityAttachmentId, request.DeletedBy ?? "Unknown", cancellationToken);
            return Unit.Value;
        }
    }
}
