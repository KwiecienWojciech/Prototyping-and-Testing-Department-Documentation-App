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
    public class PrototypeTestingCenterAttachmentsService : IPrototypeTestingCenterAttachmentsService
    {
        private readonly IAzureBlobService _blobService;
        private readonly IApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IAttachmentDeletionLogger _deletionLogger;

        public PrototypeTestingCenterAttachmentsService(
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

        public async Task<TestingCenterAttachment> CreateAndUploadAsync(
            IFormFile file,
            int prototypeOrderId,
            string? description,
            string uploadedBy, // NEW
            CancellationToken cancellationToken)
        {
            var fileName = Path.GetFileName(file.FileName);
            var folder = $"prototypeorder_{prototypeOrderId}";
            var container = _configuration["AzureStorage:PrototypingTestingCenterAttachmentsContainerName"];

            using var stream = file.OpenReadStream();
            var contentType = file.ContentType ?? "application/octet-stream";

            var uri = await _blobService.UploadAsync(stream, fileName, folder, contentType, description, container);

            var testingCenterQualityAttachment = new TestingCenterAttachment
            {
                FileName = fileName,
                BlobUri = uri,
                UploadedAt = DateTime.UtcNow,
                PrototypeOrderId = prototypeOrderId,
                Description = description,
                UploadedBy = uploadedBy // NEW
            };

            _context.TestingCenterAttachments.Add(testingCenterQualityAttachment);
            await _context.SaveChangesAsync(cancellationToken);

            return testingCenterQualityAttachment;
        }

        public async Task DeleteAttachmentAsync(int testingCenterAttachmentId, string deletedBy, CancellationToken cancellationToken)
        {
            var testingCenterQualityAttachment = await _context.TestingCenterAttachments
                .Include(a => a.PrototypeOrder)
                .FirstOrDefaultAsync(a => a.Id == testingCenterAttachmentId, cancellationToken);

            if (testingCenterQualityAttachment == null)
                throw new Exception("Process Quality attachment not found");

            var container = _configuration["AzureStorage:PrototypingTestingCenterAttachmentsContainerName"];
            await _blobService.DeleteAsync(testingCenterQualityAttachment.BlobUri, container);

            var prototypeName = testingCenterQualityAttachment.PrototypeOrder?.Name ?? "unknown";
            var productId = testingCenterQualityAttachment.PrototypeOrder?.ProductId ?? "unknown";

            // 2) log do SQL (ZANIM usuniesz rekord, masz wszystkie dane)
            await _deletionLogger.LogAsync(
                attachmentType: "TestingCenter",
                attachmentId: testingCenterQualityAttachment.Id,
                prototypeOrderId: testingCenterQualityAttachment.PrototypeOrderId,
                fileName: testingCenterQualityAttachment.FileName,
                deletedBy: deletedBy,
                prototypeName: prototypeName,
                productId: productId,
                cancellationToken: cancellationToken);

            _context.TestingCenterAttachments.Remove(testingCenterQualityAttachment);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
