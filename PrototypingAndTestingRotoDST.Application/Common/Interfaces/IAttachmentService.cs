// Application/Common/Interfaces/IAttachmentService.cs
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Domain.Entities;

public interface IAttachmentService
{
    Task<Attachment> CreateAndUploadAsync(IFormFile file, int testOrderId, string description, string uploadedBy, CancellationToken cancellationToken);
    Task DeleteAttachmentAsync(int attachmentId, CancellationToken cancellationToken);

}
