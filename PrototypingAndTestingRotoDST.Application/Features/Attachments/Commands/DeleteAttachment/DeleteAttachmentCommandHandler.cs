using MediatR;
using PrototypingAndTestingRotoDST.Application.Attachments.Commands.DeleteAttachment;

public class DeleteAttachmentCommandHandler : IRequestHandler<DeleteAttachmentCommand, Unit>
{
    private readonly IAttachmentService _attachmentService;

    public DeleteAttachmentCommandHandler(IAttachmentService attachmentService)
    {
        _attachmentService = attachmentService;
    }

    public async Task<Unit> Handle(DeleteAttachmentCommand request, CancellationToken cancellationToken)
    {
        await _attachmentService.DeleteAttachmentAsync(request.AttachmentId, cancellationToken);
        return Unit.Value;
    }
}
