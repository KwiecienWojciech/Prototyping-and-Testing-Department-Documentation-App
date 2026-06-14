// Controllers/PrototypeGeneralObservationAttachmentController.cs
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservationAttachments.Commands.Delete;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservationAttachments.Commands.Upload;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservationAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Controllers
{
    [Route("PrototypeGeneralObservationAttachments")]
    public class PrototypeGeneralObservationAttachmentController : Controller
    {
        private readonly IMediator _mediator;

        public PrototypeGeneralObservationAttachmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [RequestSizeLimit(104_857_600)]
        [HttpPost("Upload")]
        public async Task<IActionResult> Upload(
    [FromForm] int generalObservationId,
    [FromForm] IFormFile file,
    [FromForm] string? description)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file provided.");

            try
            {
                var result = await _mediator.Send(new UploadPrototypeGeneralObservationAttachmentCommand
                {
                    GeneralObservationId = generalObservationId,
                    File = file,
                    Description = description
                });

                if (result == null)
                    return StatusCode(500, "Upload failed: result was null");

                return Json(new
                {
                    id = result.Id,
                    generalObservationId = result.PrototypeGeneralObservationId,
                    fileName = result.FileName,
                    blobUri = result.BlobUri,
                    description = result.Description,
                    uploadedAt = result.UploadedAt.ToString("o"),
                    uploadedBy = result.UploadedBy
                });
            }
            catch (Exception ex)
            {
                // loguj wyjątek, np. Serilog / ILogger / Console.WriteLine
                Console.WriteLine("Upload failed: " + ex.ToString());
                return StatusCode(500, "Internal server error during upload: " + ex.Message);
            }
        }


        [HttpPost("Delete")]
        // [ValidateAntiForgeryToken] – usuń jeśli używasz fetch() i JSON!
        public async Task<IActionResult> Delete([FromBody] DeletePrototypeGeneralObservationAttachmentDto dto)
        {
            if (dto == null || dto.PrototypeGeneralObservationAttachmentId <= 0)
                return BadRequest("Invalid data.");

            await _mediator.Send(new DeletePrototypeGeneralObservationAttachmentCommand
            {
                PrototypeGeneralObservationAttachmentId = dto.PrototypeGeneralObservationAttachmentId
            });

            return Ok();
        }

    }
}
