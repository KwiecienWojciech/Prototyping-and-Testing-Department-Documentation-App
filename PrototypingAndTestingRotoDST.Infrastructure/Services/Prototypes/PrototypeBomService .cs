using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Logs;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services.Prototypes
{
    public class PrototypeBomService : IPrototypeBomService
    {
        private readonly IAzureBlobService _blob;
        private readonly IApplicationDbContext _ctx;
        private readonly IConfiguration _cfg;
        private readonly IAttachmentDeletionLogger _deletionLogger;

        public PrototypeBomService(
            IAzureBlobService blob,
            IApplicationDbContext ctx,
            IConfiguration cfg,
            IAttachmentDeletionLogger deletionLogger)
        {
            _blob = blob;
            _ctx = ctx;
            _cfg = cfg;
            _deletionLogger = deletionLogger;
        }

        public async Task<BomAttachment> CreateAndUploadAsync(IFormFile file, int prototypeOrderId, string uploadedBy, CancellationToken ct)
        {
            // Enforce single BOM at service level
            var existing = await _ctx.BomAttachments.AsNoTracking()
                .FirstOrDefaultAsync(x => x.PrototypeOrderId == prototypeOrderId, ct);
            if (existing != null)
                throw new InvalidOperationException("BOM already exists for this prototype.");

            var container = _cfg["AzureStorage:PrototypingBomContainerName"]; // "prototypingbom"
            var fileName = Path.GetFileName(file.FileName);
            var folder = $"prototypeorder_{prototypeOrderId}/bom";
            var contentType = file.ContentType ?? "application/octet-stream";

            using var stream = file.OpenReadStream();
            var blobUri = await _blob.UploadAsync(stream, fileName, folder, contentType, description: null, customContainer: container);

            var entity = new BomAttachment
            {
                PrototypeOrderId = prototypeOrderId,
                FileName = fileName,
                BlobUri = blobUri,
                ContentType = contentType,
                SizeBytes = file.Length,
                UploadedBy = uploadedBy,
                UploadedAt = DateTime.UtcNow
            };

            _ctx.BomAttachments.Add(entity);
            try
            {
                await _ctx.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                // Unique index guard for race conditions
                await _blob.DeleteAsync(blobUri, container);
                throw;
            }

            return entity;
        }

        public async Task DeleteAsync(int prototypeOrderId, string deletedBy, CancellationToken ct)
        {
            var entity = await _ctx.BomAttachments
                .Include(x => x.PrototypeOrder)
                .FirstOrDefaultAsync(x => x.PrototypeOrderId == prototypeOrderId, ct);

            if (entity == null) return; // idempotent

            var container = _cfg["AzureStorage:PrototypingBomContainerName"]; // "prototypingbom"
            await _blob.DeleteAsync(entity.BlobUri, container);

            var prototypeName = entity.PrototypeOrder?.Name ?? "unknown";
            var productId = entity.PrototypeOrder?.ProductId ?? "unknown";

            await _deletionLogger.LogAsync(
                attachmentType: "BOM",
                attachmentId: entity.Id,
                prototypeOrderId: entity.PrototypeOrderId,
                fileName: entity.FileName,
                deletedBy: deletedBy,
                prototypeName: prototypeName,
                productId: productId,
                cancellationToken: ct);

            _ctx.BomAttachments.Remove(entity);
            await _ctx.SaveChangesAsync(ct);
        }

        public Task<BomAttachment?> GetAsync(int prototypeOrderId, CancellationToken ct)
        {
            return _ctx.BomAttachments.AsNoTracking()
                .FirstOrDefaultAsync(x => x.PrototypeOrderId == prototypeOrderId, ct);
        }
    }
}
