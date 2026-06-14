// Application/Features/Prototypes/PrototypeGeneralObservationAttachments/Commands/Delete/DeletePrototypeGeneralObservationAttachmentCommand.cs
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservationAttachments.Commands.Delete
{
    public class DeletePrototypeGeneralObservationAttachmentCommand : IRequest<Unit>
    {
        public int PrototypeGeneralObservationAttachmentId { get; set; }
    }
}
