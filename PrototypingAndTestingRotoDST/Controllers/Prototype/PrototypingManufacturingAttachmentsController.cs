using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces; // IAzureBlobService
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Commands.Delete;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Commands.Upload;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Queries;

namespace PrototypingAndTestingRotoDST.Controllers.Prototype
{
    [Route("ManufacturingAttachments")]
    public class PrototypingManufacturingAttachmentsController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IAzureBlobService _blob;

        public PrototypingManufacturingAttachmentsController(IMediator mediator, IAzureBlobService blob)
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
        // [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadManufacturingAttachment(
            [FromForm] int prototypeOrderId,
            [FromForm] IFormFile file,
            [FromForm] string? description)
        {
            if (prototypeOrderId <= 0)
                return BadRequest("Invalid prototypeOrderId.");

            if (file is null || file.Length == 0)
                return BadRequest("No file provided.");

            var result = await _mediator.Send(new UploadManufacturingAttachmentCommand
            {
                PrototypeOrderId = prototypeOrderId,
                File = file,
                Description = description
            });

            return Json(new
            {
                id = result.Id,
                fileName = result.FileName,
                blobUri = result.BlobUri,
                description = result.Description,
                uploadedAt = result.UploadedAt.ToString("o"),
                uploadedBy = result.UploadedBy
            });
        }

        /// <summary>
        /// Deletes an attachment (by id) and returns 200 OK on success.
        /// </summary>
        [HttpPost("Delete")]
        // [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromBody] DeleteManufacturingAttachmentDto dto)
        {
            if (dto is null || dto.ManufacturingAttachmentId <= 0)
                return BadRequest("Invalid data.");

            var deletedBy =
                User?.Identity?.Name
                ?? User?.FindFirstValue(ClaimTypes.Name)
                ?? User?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? "Unknown";

            await _mediator.Send(new DeleteManufacturingAttachmentCommand
            {
                ManufacturingAttachmentId = dto.ManufacturingAttachmentId,
                DeletedBy = deletedBy
            });

            return Ok();
        }

        /// <summary>
        /// Streams the file via backend as attachment (Content-Disposition) to avoid CORS/viewers.
        /// </summary>
        [HttpGet("Download")]
        public async Task<IActionResult> Download([FromQuery] int id)
        {
            if (id <= 0) return BadRequest("Invalid id.");

            var meta = await _mediator.Send(new GetManufacturingAttachmentForDownloadQuery { Id = id });
            if (meta is null) return NotFound();

            var (stream, contentType) = await _blob.OpenReadAsync(meta.BlobUri);

            Response.Headers["X-Content-Type-Options"] = "nosniff";

            return File(
                fileStream: stream,
                contentType: string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType,
                fileDownloadName: meta.FileName
            );
        }
    }
}
