using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Commands.CreateFmea;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services
{
    public class FmeaAttachmentService : IFmeaAttachmentService
    {
        private readonly IAzureBlobService _blobService;
        private readonly IApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public FmeaAttachmentService(
            IAzureBlobService blobService,
            IApplicationDbContext context,
            IConfiguration configuration)
        {
            _blobService = blobService;
            _context = context;
            _configuration = configuration;
        }

        public async Task<FmeaAttachmentDto> UploadAsync(IFormFile file, int fmeaId, string description, CancellationToken cancellationToken)
        {
            var fileName = Path.GetFileName(file.FileName);
            var folder = $"fmea_{fmeaId}";
            var container = _configuration["AzureStorage:FmeaContainerName"] ?? "fmeaattachments";

            using var stream = file.OpenReadStream();
            var contentType = file.ContentType ?? "application/octet-stream";

            var uri = await _blobService.UploadAsync(stream, fileName, folder, contentType, description, container);

            var attachment = new TestOrderFmeaAttachment
            {
                FileName = fileName,
                BlobUri = uri,
                Description = description,
                FmeaId = fmeaId // 🧩 <– TO BYŁO POTRZEBNE
            };


            _context.testOrderFmeaAttachments.Add(attachment);
            await _context.SaveChangesAsync(cancellationToken);

            return new FmeaAttachmentDto
            {
                Id = attachment.Id,
                FileName = attachment.FileName,
                BlobUri = attachment.BlobUri,
                Description = attachment.Description
            };
        }
        public async Task DeleteAsync(int fmeaAttachmentId, CancellationToken cancellationToken)
        {
            var attachment = await _context.testOrderFmeaAttachments
                .FirstOrDefaultAsync(a => a.Id == fmeaAttachmentId, cancellationToken);

            if (attachment == null)
                throw new Exception("Fmea attachment not found");

            var container = _configuration["AzureStorage:FmeaContainerName"];
            await _blobService.DeleteAsync(attachment.BlobUri, container);

            _context.testOrderFmeaAttachments.Remove(attachment);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
