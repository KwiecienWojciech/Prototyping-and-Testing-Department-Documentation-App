using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypePhotos.Commands.Delete;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypePhotos.Commands.Upload;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypePhotos.Queries.Get;

namespace PrototypingAndTestingRotoDST.Controllers.Prototype
{
    [Authorize]
    [Route("PrototypePhotos")]
    public class PrototypePhotosController : Controller
    {
        // Attribute arguments must be compile-time constants.
        private const long TenGiB = 10L * 1024 * 1024 * 1024; // 10 GiB in bytes

        private readonly IMediator _mediator;
        private readonly ILogger<PrototypePhotosController> _logger;

        public PrototypePhotosController(IMediator mediator, ILogger<PrototypePhotosController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        /// <summary>
        /// Returns list of photos for a given prototype order.
        /// </summary>
        [HttpGet("List")]
        public async Task<IActionResult> List([FromQuery] int prototypeOrderId)
        {
            if (prototypeOrderId <= 0)
                return BadRequest(new { error = "Invalid prototypeOrderId." });

            var data = await _mediator.Send(new GetPrototypePhotosQuery { PrototypeOrderId = prototypeOrderId });
            return Json(data);
        }

        /// <summary>
        /// Upload photos or videos.
        /// </summary>
        [HttpPost("Upload")]
        [ValidateAntiForgeryToken] // important: frontend must send RequestVerificationToken
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(TenGiB)] // Increase max request body size to 10 GiB
        [RequestFormLimits(MultipartBodyLengthLimit = TenGiB)] // Allow multipart body up to 10 GiB
        public async Task<IActionResult> Upload(
            [FromQuery] int prototypeOrderId,
            [FromForm] List<IFormFile> files)
        {
            if (prototypeOrderId <= 0)
                return BadRequest(new { error = "Invalid prototypeOrderId." });

            if (files == null || files.Count == 0)
                return BadRequest(new { error = "No files provided." });

            try
            {
                _logger.LogInformation("Upload started for PrototypeOrderId={PrototypeOrderId}, Files={Count}", prototypeOrderId, files.Count);

                var result = await _mediator.Send(new UploadPrototypePhotosCommand
                {
                    PrototypeOrderId = prototypeOrderId,
                    Files = files
                });

                _logger.LogInformation("Upload finished for PrototypeOrderId={PrototypeOrderId}, Uploaded={Count}", prototypeOrderId, result?.Count ?? 0);

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Upload failed for PrototypeOrderId={PrototypeOrderId}", prototypeOrderId);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    error = "Upload failed.",
                    detail = ex.Message
                });
            }
        }

        public record DeletePhotoDto(int PhotoId);

        /// <summary>
        /// Deletes photo via POST.
        /// </summary>
        [HttpPost("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePost([FromBody] DeletePhotoDto dto)
        {
            if (dto is null || dto.PhotoId <= 0)
                return BadRequest(new { error = "Invalid photo id." });

            try
            {
                await _mediator.Send(new DeletePrototypePhotoCommand { PhotoId = dto.PhotoId });
                _logger.LogInformation("Photo {PhotoId} deleted", dto.PhotoId);
                return Ok(new { ok = true });
            }
            catch (KeyNotFoundException)
            {
                _logger.LogWarning("Photo {PhotoId} not found", dto.PhotoId);
                return NotFound(new { error = "Photo not found." });
            }
            catch (Azure.RequestFailedException ex) when (ex.Status == 404)
            {
                _logger.LogWarning("Blob for photo {PhotoId} not found in storage", dto.PhotoId);
                // Blob does not exist – treat as success on API side
                return Ok(new { ok = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Delete failed for PhotoId={PhotoId}", dto.PhotoId);
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Internal server error." });
            }
        }

        /// <summary>
        /// Optional DELETE endpoint (e.g., for Postman).
        /// </summary>
        [HttpDelete("Delete/{photoId:int}")]
        public async Task<IActionResult> Delete(int photoId)
        {
            if (photoId <= 0) return BadRequest(new { error = "Invalid photo id." });

            try
            {
                await _mediator.Send(new DeletePrototypePhotoCommand { PhotoId = photoId });
                _logger.LogInformation("Photo {PhotoId} deleted via DELETE", photoId);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                _logger.LogWarning("Photo {PhotoId} not found via DELETE", photoId);
                return NotFound(new { error = "Photo not found." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Delete failed via DELETE for PhotoId={PhotoId}", photoId);
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Internal server error." });
            }
        }
    }
}
