// Infrastructure/Services/AttachmentService.cs
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Domain.Entities;

public class AttachmentService : IAttachmentService
{
    private readonly IAzureBlobService _blobService;
    private readonly IApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AttachmentService(
        IAzureBlobService blobService,
        IApplicationDbContext context,
        IConfiguration configuration)
    {
        _blobService = blobService;
        _context = context;
        _configuration = configuration;
    }

    public async Task<Attachment> CreateAndUploadAsync(
        IFormFile file,
        int testOrderId,
        string? description,
        string uploadedBy, // NEW
        CancellationToken cancellationToken)
    {
        var fileName = Path.GetFileName(file.FileName);
        var folder = $"testorder_{testOrderId}";
        var container = _configuration["AzureStorage:ContainerName"] ?? "attachments";

        using var stream = file.OpenReadStream();
        var contentType = file.ContentType ?? "application/octet-stream";

        var uri = await _blobService.UploadAsync(stream, fileName, folder, contentType, description, container);

        var attachment = new Attachment
        {
            FileName = fileName,
            BlobUri = uri,
            UploadedAt = DateTime.UtcNow,
            TestOrderId = testOrderId,
            Description = description,
            UploadedBy = uploadedBy // NEW
        };

        _context.Attachments.Add(attachment);
        await _context.SaveChangesAsync(cancellationToken);

        return attachment;
    }

    public async Task DeleteAttachmentAsync(int attachmentId, CancellationToken cancellationToken)
    {
        var attachment = await _context.Attachments
            .FirstOrDefaultAsync(a => a.Id == attachmentId, cancellationToken);

        if (attachment == null)
            throw new Exception("Attachment not found");

        var container = _configuration["AzureStorage:ContainerName"];
        await _blobService.DeleteAsync(attachment.BlobUri, container);

        _context.Attachments.Remove(attachment);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
