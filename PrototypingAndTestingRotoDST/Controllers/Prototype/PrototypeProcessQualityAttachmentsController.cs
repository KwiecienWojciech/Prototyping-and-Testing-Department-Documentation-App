using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Commands.Delete;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Commands.Upload;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Queries; // <- tutaj będzie Query i VM

namespace PrototypingAndTestingRotoDST.Controllers.Prototype
{
    [Route("ProcessQualityAttachments")]
    public class PrototypeProcessQualityAttachmentsController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IAzureBlobService _blobService;

        public PrototypeProcessQualityAttachmentsController(IMediator mediator, IAzureBlobService blobService)
        {
            _mediator = mediator;
            _blobService = blobService;
        }

        [HttpPost("Upload")]
        [RequestSizeLimit(104_857_600)] // 100 MB
        [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
        public async Task<IActionResult> UploadProcessQualityAttachment(
            [FromForm] int prototypeOrderId,
            [FromForm] IFormFile file,
            [FromForm] string? description)
        {
            if (prototypeOrderId <= 0)
                return BadRequest("Invalid prototypeOrderId.");

            if (file is null || file.Length == 0)
                return BadRequest("No file provided.");

            var result = await _mediator.Send(new UploadProcessQualityAttachmentCommand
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

        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteProcessQualityAttachmentDto dto)
        {
            if (dto is null || dto.ProcessQualityAttachmentId <= 0)
                return BadRequest("Invalid data.");

            var deletedBy =
                User?.Identity?.Name
                ?? User?.FindFirstValue(ClaimTypes.Name)
                ?? User?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? "Unknown";

            await _mediator.Send(new DeleteProcessQualityAttachmentCommand
            {
                ProcessQualityAttachmentId = dto.ProcessQualityAttachmentId,
                DeletedBy = deletedBy
            });

            return Ok();
        }

        /// <summary>
        /// Downloads an attachment as a file (always Content-Disposition: attachment).
        /// </summary>
        [HttpGet("Download")]
        public async Task<IActionResult> Download([FromQuery] int id)
        {
            if (id <= 0)
                return BadRequest("Invalid id.");

            // Wywołanie query
            var meta = await _mediator.Send(new GetProcessQualityAttachmentForDownloadQuery { Id = id });
            if (meta is null)
                return NotFound();

            var (stream, contentType) = await _blobService.OpenReadAsync(meta.BlobUri);

            var safeContentType = string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType;
            Response.Headers["X-Content-Type-Options"] = "nosniff";

            return File(stream, safeContentType, fileDownloadName: meta.FileName);
        }
    }
}
