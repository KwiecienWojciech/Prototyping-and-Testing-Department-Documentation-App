using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Logs;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services.Prototypes
{
    public class PrototypeProcessQualityAttachmentsService : IPrototypeProcessQualityAttachmentsService
    {
        private readonly IAzureBlobService _blobService;
        private readonly IApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IAttachmentDeletionLogger _deletionLogger;

        public PrototypeProcessQualityAttachmentsService(
            IAzureBlobService blobService,
            IApplicationDbContext context,
            IConfiguration configuration,
            IAttachmentDeletionLogger deletionLogger)
        {
            _blobService = blobService;
            _context = context;
            _configuration = configuration;
            _deletionLogger = deletionLogger;
        }

        public async Task<ProcessQualityAttachment> CreateAndUploadAsync(
            IFormFile file,
            int prototypeOrderId,
            string? description,
            string uploadedBy, // NEW
            CancellationToken cancellationToken)
        {
            var fileName = Path.GetFileName(file.FileName);
            var folder = $"prototypeorder_{prototypeOrderId}";
            var container = _configuration["AzureStorage:PrototypingProcessQualityAttachmentsContainerName"];

            using var stream = file.OpenReadStream();
            var contentType = file.ContentType ?? "application/octet-stream";

            var uri = await _blobService.UploadAsync(stream, fileName, folder, contentType, description, container);

            var processQualityAttachment = new ProcessQualityAttachment
            {
                FileName = fileName,
                BlobUri = uri,
                UploadedAt = DateTime.UtcNow,
                PrototypeOrderId = prototypeOrderId,
                Description = description,
                UploadedBy = uploadedBy // NEW
            };

            _context.ProcessQualityAttachments.Add(processQualityAttachment);
            await _context.SaveChangesAsync(cancellationToken);

            return processQualityAttachment;
        }

        public async Task DeleteAttachmentAsync(int processQualityAttachmentId, string deletedBy, CancellationToken cancellationToken)
        {
            var processQualityAttachment = await _context.ProcessQualityAttachments
                .Include(a => a.PrototypeOrder)
                .FirstOrDefaultAsync(a => a.Id == processQualityAttachmentId, cancellationToken);

            if (processQualityAttachment == null)
                throw new Exception("Process Quality attachment not found");

            var container = _configuration["AzureStorage:PrototypingProcessQualityAttachmentsContainerName"];
            await _blobService.DeleteAsync(processQualityAttachment.BlobUri, container);

            var prototypeName = processQualityAttachment.PrototypeOrder?.Name ?? "unknown";
            var productId = processQualityAttachment.PrototypeOrder?.ProductId ?? "unknown";

            // 2) log do SQL (ZANIM usuniesz rekord, masz wszystkie dane)
            await _deletionLogger.LogAsync(
                attachmentType: "ProcessQuality",
                attachmentId: processQualityAttachment.Id,
                prototypeOrderId: processQualityAttachment.PrototypeOrderId,
                fileName: processQualityAttachment.FileName,
                deletedBy: deletedBy,
                prototypeName: prototypeName,
                productId: productId,
                cancellationToken: cancellationToken);

            _context.ProcessQualityAttachments.Remove(processQualityAttachment);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
