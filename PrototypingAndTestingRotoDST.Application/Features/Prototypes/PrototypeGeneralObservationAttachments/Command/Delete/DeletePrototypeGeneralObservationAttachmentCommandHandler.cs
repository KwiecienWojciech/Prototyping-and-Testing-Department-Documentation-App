// Application/Features/Prototypes/PrototypeGeneralObservationAttachments/Commands/Delete/DeletePrototypeGeneralObservationAttachmentCommandHandler.cs
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservationAttachments.Commands.Delete
{
    public class DeletePrototypeGeneralObservationAttachmentCommandHandler
        : IRequestHandler<DeletePrototypeGeneralObservationAttachmentCommand, Unit>
    {
        private readonly IPrototypeGeneralObservationAttachmentService _service;

        public DeletePrototypeGeneralObservationAttachmentCommandHandler(
            IPrototypeGeneralObservationAttachmentService service)
        {
            _service = service;
        }

        public async Task<Unit> Handle(DeletePrototypeGeneralObservationAttachmentCommand request, CancellationToken cancellationToken)
        {
            await _service.DeleteAsync(request.PrototypeGeneralObservationAttachmentId, cancellationToken);
            return Unit.Value;
        }
    }
}
