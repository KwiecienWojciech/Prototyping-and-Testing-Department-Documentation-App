using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Commands.DeleteObservationAttachment;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Commands.UploadObservationAttachment;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Controllers
{
    [Route("ObservationAttachments")]
    public class ObservationAttachmentController : Controller
    {
        private readonly IMediator _mediator;

        public ObservationAttachmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [RequestSizeLimit(104_857_600)]
        [HttpPost("Upload")]
        public async Task<IActionResult> UpploadObservationAttachment(
            [FromForm] int observationId,
            [FromForm] IFormFile file,
            [FromForm] string description)
        { 
            if (file == null || file.Length == 0)
                return BadRequest("No file provided.");

            var result = await _mediator.Send(new UploadObservationAttachmentCommand
            {
                ObservationId = observationId,
                File = file,
                Description = description
            });

            return Json(new
            {
                id = result.Id,
                fileName = result.FileName,
                blobUri = result.BlobUri,
                description = result.Description
            });
        }

        [HttpPost("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromBody]DeleteObservationAttachmentDto dto)
        {
            if (dto == null || dto.ObservationAttachmentId <= 0)
            {
                return BadRequest("Invalid data.");
            }

            await _mediator.Send(new DeleteObservationAttachmentCommand()
            {
                ObservationAttachmentId = dto.ObservationAttachmentId
            });

            return Ok();


        }
    }
}
