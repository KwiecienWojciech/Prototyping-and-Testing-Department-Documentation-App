using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Commands.Upload;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Commands.Delete;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Commands.Upload;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Queries;

namespace PrototypingAndTestingRotoDST.Controllers.Prototype
{
    [Route("ProductQualityAttachments")]
    public class PrototypeProductQualityAttachmentsController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IAzureBlobService _blob;

        public PrototypeProductQualityAttachmentsController(IMediator mediator, IAzureBlobService blob)
        {
            _mediator = mediator;
            _blob = blob;
        }

        /// <summary>
        /// Uploads a file and returns metadata including UploadedAt and UploadedBy.
        /// </summary>
        [HttpPost("Upload")]
        [RequestSizeLimit(104_857_600)] // 100 MB
        [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
        // [ValidateAntiForgeryToken] // Uncomment if you include an anti-forgery token in the form
        public async Task<IActionResult> UploadProductQualityAttachment(
            [FromForm] int prototypeOrderId,
            [FromForm] IFormFile file,
            [FromForm] string? description)
        {
            // Basic validations
            if (prototypeOrderId <= 0)
                return BadRequest("Invalid testOrderId.");

            if (file is null || file.Length == 0)
                return BadRequest("No file provided.");

            // Send command via MediatR
            var result = await _mediator.Send(new UploadProductQualityAttachmentCommand
            {
                PrototypeOrderId = prototypeOrderId,
                File = file,
                Description = description
            });

            // Return full payload expected by the frontend JS
            return Json(new
            {
                id = result.Id,
                fileName = result.FileName,
                blobUri = result.BlobUri,
                description = result.Description,
                uploadedAt = result.UploadedAt.ToString("o"), // ISO 8601, e.g., 2025-09-03T09:41:00.0000000Z
                uploadedBy = result.UploadedBy                  // e.g., "Jan Kowalski"
            });
        }

        /// <summary>
        /// Deletes an attachment (by id) and returns 200 OK on success.
        /// </summary>
        [HttpPost("Delete")]
        // [ValidateAntiForgeryToken] // Uncomment if you include an anti-forgery token in the request
        public async Task<IActionResult> Delete([FromBody] DeleteProductQualityAttachmentDto dto)
        {
            if (dto is null || dto.ProductQualityAttachmentId <= 0)
                return BadRequest("Invalid data.");

            // Kto kasuje (weź nazwę z konta lub inny claim)
            var deletedBy =
                User?.Identity?.Name
                ?? User?.FindFirstValue(ClaimTypes.Name)
                ?? User?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? "Unknown";

            await _mediator.Send(new DeleteProductQualityAttachmentCommand
            {
                ProductQualityAttachmentId = dto.ProductQualityAttachmentId,
                DeletedBy = deletedBy
            });

            return Ok(); // No redirect
        }

        [HttpGet("Download")]
        public async Task<IActionResult> Download([FromQuery] int id)
        {
            if (id <= 0) return BadRequest("Invalid id.");

            var meta = await _mediator.Send(new GetProductQualityAttachmentForDownloadQuery { Id = id });
            if (meta is null) return NotFound();

            var (stream, contentType) = await _blob.OpenReadAsync(meta.BlobUri);
            Response.Headers["X-Content-Type-Options"] = "nosniff";
            return File(stream, string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType, fileDownloadName: meta.FileName);
        }
    }
}
