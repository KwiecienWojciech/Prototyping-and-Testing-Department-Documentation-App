// Infrastructure/Services/Prototypes/PrototypeGeneralObservationAttachmentService.cs
using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservationAttachments.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services.Prototypes
{
    public class PrototypeGeneralObservationAttachmentService : IPrototypeGeneralObservationAttachmentService
    {
        private readonly IAzureBlobService _blobService;
        private readonly IApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IHostEnvironment _env;
        private readonly ICurrentUserService _currentUser;

        public PrototypeGeneralObservationAttachmentService(
            IAzureBlobService blobService,
            IApplicationDbContext context,
            IConfiguration configuration,
            IHostEnvironment env,
            ICurrentUserService currentUser)
        {
            _blobService = blobService;
            _context = context;
            _configuration = configuration;
            _env = env;
            _currentUser = currentUser;
        }

        public async Task<PrototypeGeneralObservationAttachmentDto> UploadAsync(
            IFormFile file,
            int generalObservationId,
            string description,
            CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is required.", nameof(file));

            var fileName = Path.GetFileName(file.FileName);
            var contentType = string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType;

            // Container for Prototype General Observation
            var container = _configuration["AzureStorage:PrototypeGeneralObservationContainerName"];
            if (string.IsNullOrWhiteSpace(container))
                throw new InvalidOperationException("AzureStorage:PrototypeGeneralObservationContainerName is not configured.");

            // dev/prod folder prefix
            var envPrefix = _env.IsDevelopment() ? "dev" : "prod";
            var folder = $"{envPrefix}/prototype-general-observations/{generalObservationId}";

            using var stream = file.OpenReadStream();
            var blobUri = await _blobService.UploadAsync(stream, fileName, folder, contentType, description, container);

            var uploadedAt = DateTime.UtcNow;
            var uploadedBy = HumanizeNameFromEmail(_currentUser.Email);

            var entity = new PrototypeGeneralObservationAttachment
            {
                PrototypeGeneralObservationId = generalObservationId, // ZMIANA
                FileName = fileName,
                BlobUri = blobUri,
                Description = description,
                UploadedAt = uploadedAt,
                UploadedBy = uploadedBy
            };


            _context.PrototypeGeneralObservationAttachments.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return new PrototypeGeneralObservationAttachmentDto
            {
                Id = entity.Id,
                PrototypeGeneralObservationId = entity.PrototypeGeneralObservationId,
                FileName = entity.FileName,
                BlobUri = entity.BlobUri,
                Description = entity.Description ?? string.Empty,
                UploadedAt = entity.UploadedAt,
                UploadedBy = entity.UploadedBy
            };
        }

        public async Task DeleteAsync(int prototypeGeneralObservationAttachmentId, CancellationToken cancellationToken)
        {
            var attachment = await _context.PrototypeGeneralObservationAttachments
                .FirstOrDefaultAsync(a => a.Id == prototypeGeneralObservationAttachmentId, cancellationToken);

            if (attachment == null)
                throw new Exception("General observation attachment not found");

            var container = _configuration["AzureStorage:PrototypeGeneralObservationContainerName"];
            await _blobService.DeleteAsync(attachment.BlobUri, container);

            _context.PrototypeGeneralObservationAttachments.Remove(attachment);
            await _context.SaveChangesAsync(cancellationToken);
        }

        // "jan.kowalski@..." -> "Jan Kowalski"
        private static string HumanizeNameFromEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return "Unknown User";
            var atIdx = email.IndexOf('@');
            var local = atIdx > 0 ? email[..atIdx] : email;
            var parts = local.Split(new[] { '.', '_', '-' }, StringSplitOptions.RemoveEmptyEntries);

            string first = parts.Length > 0 ? parts[0] : "Unknown";
            string last = parts.Length > 1 ? parts[1] : string.Empty;

            TextInfo ti = CultureInfo.InvariantCulture.TextInfo;
            string Fix(string s) => ti.ToTitleCase(s.ToLowerInvariant());

            var firstName = Fix(first);
            var lastName = string.IsNullOrEmpty(last) ? string.Empty : Fix(last);

            return string.IsNullOrEmpty(lastName) ? firstName : $"{firstName} {lastName}";
        }
    }
}
