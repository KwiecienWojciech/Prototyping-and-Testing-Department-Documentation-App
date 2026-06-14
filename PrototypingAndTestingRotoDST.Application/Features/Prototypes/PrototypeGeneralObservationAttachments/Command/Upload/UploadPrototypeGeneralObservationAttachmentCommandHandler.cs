// Application/Features/Prototypes/PrototypeGeneralObservationAttachments/Commands/Upload/UploadPrototypeGeneralObservationAttachmentCommandHandler.cs
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservationAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservationAttachments.Commands.Upload
{
    public class UploadPrototypeGeneralObservationAttachmentCommandHandler
        : IRequestHandler<UploadPrototypeGeneralObservationAttachmentCommand, PrototypeGeneralObservationAttachmentDto>
    {
        private readonly IPrototypeGeneralObservationAttachmentService _service;

        public UploadPrototypeGeneralObservationAttachmentCommandHandler(
            IPrototypeGeneralObservationAttachmentService service)
        {
            _service = service;
        }

        public Task<PrototypeGeneralObservationAttachmentDto> Handle(
            UploadPrototypeGeneralObservationAttachmentCommand request,
            CancellationToken cancellationToken)
        {
            return _service.UploadAsync(
                request.File,
                request.GeneralObservationId,
                request.Description ?? string.Empty,
                cancellationToken);
        }
    }
}
