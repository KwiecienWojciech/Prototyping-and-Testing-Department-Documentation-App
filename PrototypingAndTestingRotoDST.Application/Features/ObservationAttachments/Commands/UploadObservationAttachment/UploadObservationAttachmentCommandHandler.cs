using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Commands.UploadObservationAttachment;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Handlers
{
    public class UploadObservationAttachmentCommandHandler : IRequestHandler<UploadObservationAttachmentCommand, ObservationAttachmentDto>
    {
        private readonly IObservationAttachmentService _attachmentService;

        public UploadObservationAttachmentCommandHandler(IObservationAttachmentService attachmentService)
        {
            _attachmentService = attachmentService;
        }

        public async Task<ObservationAttachmentDto> Handle(UploadObservationAttachmentCommand request, CancellationToken cancellationToken)
        {
            return await _attachmentService.UploadAsync(request.File, request.ObservationId, request.Description, cancellationToken);
        }
    }
}
