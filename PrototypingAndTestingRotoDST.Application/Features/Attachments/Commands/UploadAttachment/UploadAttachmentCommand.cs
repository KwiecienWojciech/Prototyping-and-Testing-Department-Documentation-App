using MediatR;
using Microsoft.AspNetCore.Http;

namespace PrototypingAndTestingRotoDST.Application.Features.Attachments.Commands.UploadAttachment
{
    public class UploadAttachmentCommand : IRequest<AttachmentDto>
    {
        public int TestOrderId { get; set; }
        public IFormFile File { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
    }
}
