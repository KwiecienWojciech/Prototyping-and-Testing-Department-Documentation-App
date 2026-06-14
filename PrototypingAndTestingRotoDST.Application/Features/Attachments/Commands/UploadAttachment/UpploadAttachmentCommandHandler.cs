// Application/Features/Attachments/Commands/UploadAttachment/UploadAttachmentCommandHandler.cs
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Utils;
using PrototypingAndTestingRotoDST.Application.Features.Attachments.Commands.UploadAttachment;

public class UploadAttachmentCommandHandler : IRequestHandler<UploadAttachmentCommand, AttachmentDto>
{
    private readonly IAttachmentService _attachmentService;
    private readonly ICurrentUserService _currentUser;

    public UploadAttachmentCommandHandler(
        IAttachmentService attachmentService,
        ICurrentUserService currentUser)
    {
        _attachmentService = attachmentService;
        _currentUser = currentUser;
    }

    public async Task<AttachmentDto> Handle(UploadAttachmentCommand request, CancellationToken cancellationToken)
    {
        // 1) Get email from user context and humanize to "First Last"
        var email = _currentUser.Email;
        var uploadedBy = HumanizeName.FromEmail(email);

        // 2) Create and upload
        var attachment = await _attachmentService.CreateAndUploadAsync(
            request.File,
            request.TestOrderId,
            request.Description,
            uploadedBy,
            cancellationToken);

        // 3) Map to DTO
        return new AttachmentDto
        {
            Id = attachment.Id,
            FileName = attachment.FileName,
            BlobUri = attachment.BlobUri,
            Description = attachment.Description,
            UploadedAt = attachment.UploadedAt,
            UploadedBy = attachment.UploadedBy
        };
    }
}
