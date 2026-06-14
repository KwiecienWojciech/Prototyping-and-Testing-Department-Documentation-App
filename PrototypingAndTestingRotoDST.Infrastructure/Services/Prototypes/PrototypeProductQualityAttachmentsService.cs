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
    public class PrototypeProductQualityAttachmentsService : IPrototypeProductQualityAttachmentsService
    {
        private readonly IAzureBlobService _blobService;
        private readonly IApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IAttachmentDeletionLogger _deletionLogger;

        public PrototypeProductQualityAttachmentsService(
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

        public async Task<ProductQualityAttachment> CreateAndUploadAsync(
            IFormFile file,
            int prototypeOrderId,
            string? description,
            string uploadedBy, // NEW
            CancellationToken cancellationToken)
        {
            var fileName = Path.GetFileName(file.FileName);
            var folder = $"prototypeorder_{prototypeOrderId}";
            var container = _configuration["AzureStorage:PrototypingProductQualityAttachmentsContainerName"];

            using var stream = file.OpenReadStream();
            var contentType = file.ContentType ?? "application/octet-stream";

            var uri = await _blobService.UploadAsync(stream, fileName, folder, contentType, description, container);

            var productQualityAttachment = new ProductQualityAttachment
            {
                FileName = fileName,
                BlobUri = uri,
                UploadedAt = DateTime.UtcNow,
                PrototypeOrderId = prototypeOrderId,
                Description = description,
                UploadedBy = uploadedBy // NEW
            };

            _context.ProductQualityAttachments.Add(productQualityAttachment);
            await _context.SaveChangesAsync(cancellationToken);

            return productQualityAttachment;
        }

        public async Task DeleteAttachmentAsync(int productQualityAttachmentId, string deletedBy,  CancellationToken cancellationToken)
        {
            var productQualityAttachment = await _context.ProductQualityAttachments
                .Include(a => a.PrototypeOrder)
                .FirstOrDefaultAsync(a => a.Id == productQualityAttachmentId, cancellationToken);

            if (productQualityAttachment == null)
                throw new Exception("Product Quality attachment not found");

            var container = _configuration["AzureStorage:PrototypingProductQualityAttachmentsContainerName"];
            await _blobService.DeleteAsync(productQualityAttachment.BlobUri, container);

            var prototypeName = productQualityAttachment.PrototypeOrder?.Name ?? "unknown";
            var productId = productQualityAttachment.PrototypeOrder?.ProductId ?? "unknown";

            await _deletionLogger.LogAsync(
            attachmentType: "ProductQuality",
            attachmentId: productQualityAttachment.Id,
            prototypeOrderId: productQualityAttachment.PrototypeOrderId,
            fileName: productQualityAttachment.FileName,
            deletedBy: deletedBy,
            prototypeName: prototypeName,
            productId: productId,
            cancellationToken: cancellationToken);

            _context.ProductQualityAttachments.Remove(productQualityAttachment);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
