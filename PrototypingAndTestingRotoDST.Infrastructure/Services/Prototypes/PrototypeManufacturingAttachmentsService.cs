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
    public class PrototypeManufacturingAttachmentsService : IPrototypeManufacturingAttachmentsService
    {
        private readonly IAzureBlobService _blobService;
        private readonly IApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IAttachmentDeletionLogger _deletionLogger;

        public PrototypeManufacturingAttachmentsService(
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

        public async Task<ManufacturingAttachment> CreateAndUploadAsync(
            IFormFile file,
            int prototypeOrderId,
            string? description,
            string uploadedBy, // NEW
            CancellationToken cancellationToken)
        {
            var fileName = Path.GetFileName(file.FileName);
            var folder = $"prototypeorder_{prototypeOrderId}";
            var container = _configuration["AzureStorage:PrototypingManufacturingAttachmentsContainerName"];

            using var stream = file.OpenReadStream();
            var contentType = file.ContentType ?? "application/octet-stream";

            var uri = await _blobService.UploadAsync(stream, fileName, folder, contentType, description, container);

            var nmanufacturingAttachment = new ManufacturingAttachment
            {
                FileName = fileName,
                BlobUri = uri,
                UploadedAt = DateTime.UtcNow,
                PrototypeOrderId = prototypeOrderId,
                Description = description,
                UploadedBy = uploadedBy // NEW
            };

            _context.ManufacturingAttachments.Add(nmanufacturingAttachment);
            await _context.SaveChangesAsync(cancellationToken);

            return nmanufacturingAttachment;
        }

        public async Task DeleteAttachmentAsync(int manufacturingAttachmentId, string deletedBy, CancellationToken cancellationToken)
        {
            var manufacturingAattachment = await _context.ManufacturingAttachments
                .Include(a => a.PrototypeOrder)
                .FirstOrDefaultAsync(a => a.Id == manufacturingAttachmentId, cancellationToken);

            if (manufacturingAattachment == null)
                throw new Exception("Manufacturing attachment not found");

            var container = _configuration["AzureStorage:PrototypingManufacturingAttachmentsContainerName"];
            await _blobService.DeleteAsync(manufacturingAattachment.BlobUri, container);

            var prototypeName = manufacturingAattachment.PrototypeOrder?.Name ?? "unknown";
            var productId = manufacturingAattachment.PrototypeOrder?.ProductId ?? "unknown";

            // 2) log do SQL (ZANIM usuniesz rekord, masz wszystkie dane)
            await _deletionLogger.LogAsync(
                attachmentType: "Manufacturing",
                attachmentId: manufacturingAattachment.Id,
                prototypeOrderId: manufacturingAattachment.PrototypeOrderId,
                fileName: manufacturingAattachment.FileName,
                deletedBy: deletedBy,
                prototypeName: prototypeName,
                productId: productId,
                cancellationToken: cancellationToken);

            _context.ManufacturingAttachments.Remove(manufacturingAattachment);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
