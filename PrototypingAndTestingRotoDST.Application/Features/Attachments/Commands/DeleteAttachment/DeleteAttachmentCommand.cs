using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Attachments.Commands.DeleteAttachment
{
    public class DeleteAttachmentCommand : IRequest<Unit>
    {
        public int AttachmentId { get; set; }
    }
}
