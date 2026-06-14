using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Attachments.Commands.DeleteAttachment;
using PrototypingAndTestingRotoDST.Application.Attachments.DTOs; // DeleteAttachmentDto
using PrototypingAndTestingRotoDST.Application.Features.Attachments.Commands.UploadAttachment;

[Route("Attachments")]
public class AttachmentsController : Controller
{
    private readonly IMediator _mediator;

    public AttachmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Uploads a file and returns metadata including UploadedAt and UploadedBy.
    /// </summary>
    [HttpPost("Upload")]
    [RequestSizeLimit(104_857_600)] // 100 MB
    [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
    // [ValidateAntiForgeryToken] // Uncomment if you include an anti-forgery token in the form
    public async Task<IActionResult> UploadAttachment(
        [FromForm] int testOrderId,
        [FromForm] IFormFile file,
        [FromForm] string? description)
    {
        // Basic validations
        if (testOrderId <= 0)
            return BadRequest("Invalid testOrderId.");

        if (file is null || file.Length == 0)
            return BadRequest("No file provided.");

        // Send command via MediatR
        var result = await _mediator.Send(new UploadAttachmentCommand
        {
            TestOrderId = testOrderId,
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
    public async Task<IActionResult> Delete([FromBody] DeleteAttachmentDto dto)
    {
        if (dto is null || dto.AttachmentId <= 0)
            return BadRequest("Invalid data.");

        await _mediator.Send(new DeleteAttachmentCommand
        {
            AttachmentId = dto.AttachmentId
        });

        return Ok(); // No redirect
    }
}
