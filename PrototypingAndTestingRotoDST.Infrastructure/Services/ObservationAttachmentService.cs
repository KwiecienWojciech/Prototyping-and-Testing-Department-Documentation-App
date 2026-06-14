using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services
{
    public class ObservationAttachmentService : IObservationAttachmentService
    {
        private readonly IAzureBlobService _blobService;
        private readonly IApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public ObservationAttachmentService(
            IAzureBlobService blobService,
            IApplicationDbContext context,
            IConfiguration configuration)
        {
            _blobService = blobService;
            _context = context;
            _configuration = configuration;
        }

        public async Task<ObservationAttachmentDto> UploadAsync(IFormFile file, int observationId, string description, CancellationToken cancellationToken)
        {
            var fileName = Path.GetFileName(file.FileName);
            var folder = $"observation_{observationId}";
            var container = _configuration["AzureStorage:ObservationContainerName"] ?? "observationattachments";

            using var stream = file.OpenReadStream();
            var contentType = file.ContentType ?? "application/octet-stream";

            var uri = await _blobService.UploadAsync(stream, fileName, folder, contentType, description, container);

            var attachment = new ObservationAttachment
            {
                FileName = fileName,
                BlobUri = uri,
                UploadedAt = DateTime.UtcNow,
                ObservationId = observationId,
                Description = description
            };

            _context.ObservationAttachments.Add(attachment);
            await _context.SaveChangesAsync(cancellationToken);

            return new ObservationAttachmentDto
            {
                Id = attachment.Id,
                FileName = attachment.FileName,
                BlobUri = attachment.BlobUri,
                Description = attachment.Description
            };
        }
        public async Task DeleteAsync(int observationAttachmentId, CancellationToken cancellationToken)
        {
            var attachment = await _context.ObservationAttachments
                .FirstOrDefaultAsync(a => a.Id == observationAttachmentId, cancellationToken);

            if (attachment == null)
                throw new Exception("Observation attachment not found");

            var container = _configuration["AzureStorage:ObservationContainerName"];
            await _blobService.DeleteAsync(attachment.BlobUri, container);

            _context.ObservationAttachments.Remove(attachment);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
