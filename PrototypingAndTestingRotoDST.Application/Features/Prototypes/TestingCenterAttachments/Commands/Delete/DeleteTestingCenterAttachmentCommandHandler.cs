using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Commands.Delete;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.TestingCenterAttachments.Commands.Delete
{
    public class DeleteTestingCenterAttachmentCommandHandler : IRequestHandler<DeleteTestingCenterAttachmentCommand, Unit>
    { 
        private readonly IPrototypeTestingCenterAttachmentsService _testingCenterAttachmentService;

        public DeleteTestingCenterAttachmentCommandHandler(IPrototypeTestingCenterAttachmentsService testingCenterAttachmentService)
        {
            _testingCenterAttachmentService = testingCenterAttachmentService;
        }

        public async Task<Unit> Handle(DeleteTestingCenterAttachmentCommand request, CancellationToken cancellationToken)
        {
            await _testingCenterAttachmentService.DeleteAttachmentAsync(request.TestingCenterAttachmentId, request.DeletedBy ?? "Unknown",  cancellationToken);
            return Unit.Value;
        }
    }
}
