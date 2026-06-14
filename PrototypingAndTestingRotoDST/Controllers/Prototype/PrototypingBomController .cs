using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces; // IAzureBlobService
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Commands.Delete;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Commands.Upload;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Queries.Get; // existing GetBomQuery (by PrototypeOrderId)
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Queries.Download; // NEW: our Download Query + VM

namespace PrototypingAndTestingRotoDST.Controllers.Prototype
{
    [Route("Bom")]
    public class PrototypingBomController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IAzureBlobService _blobService;

        public PrototypingBomController(IMediator mediator, IAzureBlobService blobService)
        {
            _mediator = mediator;
            _blobService = blobService;
        }

        /// <summary>Get BOM metadata (or null) for given prototype.</summary>
        [HttpGet("Get")]
        public async Task<IActionResult> Get([FromQuery] int prototypeOrderId, CancellationToken ct)
        {
            if (prototypeOrderId <= 0) return BadRequest("Invalid prototypeOrderId.");
            var dto = await _mediator.Send(new GetBomQuery { PrototypeOrderId = prototypeOrderId }, ct);
            return Json(dto);
        }

        /// <summary>Upload single BOM. Returns metadata JSON.</summary>
        [HttpPost("Upload")]
        [RequestSizeLimit(104_857_600)] // 100 MB
        [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
        public async Task<IActionResult> Upload([FromForm] int prototypeOrderId, [FromForm] IFormFile file, CancellationToken ct)
        {
            if (prototypeOrderId <= 0) return BadRequest("Invalid prototypeOrderId.");
            if (file is null || file.Length == 0) return BadRequest("No file provided.");

            try
            {
                var result = await _mediator.Send(new UploadBomCommand
                {
                    PrototypeOrderId = prototypeOrderId,
                    File = file
                }, ct);

                return Json(new
                {
                    id = result.Id,
                    prototypeOrderId = result.PrototypeOrderId,
                    fileName = result.FileName,
                    blobUri = result.BlobUri,
                    contentType = result.ContentType,
                    sizeBytes = result.SizeBytes,
                    uploadedAt = result.UploadedAt.ToString("o"),
                    uploadedBy = result.UploadedBy
                });
            }
            catch (InvalidOperationException ex)
            {
                Response.StatusCode = StatusCodes.Status409Conflict;
                return Json(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Downloads BOM as an attachment (always forces browser download).
        /// NOTE: exactly the same UX as ProcessQualityAttachments/Download.
        /// </summary>
        [HttpGet("Download")]
        public async Task<IActionResult> Download([FromQuery] int prototypeOrderId, CancellationToken ct)
        {
            if (prototypeOrderId <= 0)
                return BadRequest("Invalid prototypeOrderId.");

            // Query DB for file name + blob uri (1:1 with PQ pattern)
            var meta = await _mediator.Send(new GetBomForDownloadQuery { PrototypeOrderId = prototypeOrderId }, ct);
            if (meta is null)
                return NotFound();

            // Open blob stream (no CORS issues since this is server-side)
            var (stream, contentType) = await _blobService.OpenReadAsync(meta.BlobUri);

            // Security + default content type
            var safeContentType = string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType;
            Response.Headers["X-Content-Type-Options"] = "nosniff";

            // This sets Content-Disposition: attachment; filename="..."
            return File(stream, safeContentType, fileDownloadName: meta.FileName);
        }

        /// <summary>Delete BOM by prototype id (idempotent). Returns 200 OK.</summary>
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteBomDto dto, CancellationToken ct)
        {
            if (dto is null || dto.PrototypeOrderId <= 0) return BadRequest("Invalid data.");

            var deletedBy =
                User?.Identity?.Name
                ?? User?.FindFirstValue(ClaimTypes.Name)
                ?? User?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? "Unknown";

            await _mediator.Send(new DeleteBomCommand
            {
                PrototypeOrderId = dto.PrototypeOrderId,
                DeletedBy = deletedBy
            }, ct);

            return Ok();
        }

        public class DeleteBomDto
        {
            public int PrototypeOrderId { get; set; }
        }
    }
}
