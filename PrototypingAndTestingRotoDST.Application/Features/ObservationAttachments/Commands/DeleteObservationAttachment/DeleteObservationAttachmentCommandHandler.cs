using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

namespace PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Commands.DeleteObservationAttachment
{
    public class DeleteObservationAttachmentCommandHandler : IRequestHandler<DeleteObservationAttachmentCommand, Unit>
    {
        private readonly IObservationAttachmentService _attachmentService;

        public DeleteObservationAttachmentCommandHandler(IObservationAttachmentService attachmentService)
        {
            _attachmentService = attachmentService;
        }

        public async Task<Unit> Handle(DeleteObservationAttachmentCommand request, CancellationToken cancellationToken)
        {
            await _attachmentService.DeleteAsync(request.ObservationAttachmentId, cancellationToken);
            return Unit.Value;
        }
    }
}
