using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Commands.DeleteFmeaAttachment;
using PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Commands.UploadFmeaAttachment;
using PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Commands.DeleteObservationAttachment;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Commands.UploadObservationAttachment;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Controllers
{
    [Route("FmeaAttachments")]
    public class FmeaAttachmentController : Controller
    {
        private readonly IMediator _mediator;

        public FmeaAttachmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [RequestSizeLimit(104_857_600)]
        [HttpPost("Upload")]
        public async Task<IActionResult> UploadFmeaAttachment(
            [FromForm] int fmeaId,
            [FromForm] IFormFile file,
            [FromForm] string description)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file provided.");

            var result = await _mediator.Send(new UploadFmeaAttachmentCommand
            {
                FmeaId = fmeaId,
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
        public async Task<IActionResult> Delete([FromBody] DeleteFmeaAttachmentDto dto)
        {
            if (dto == null || dto.FmeaAttachmentId <= 0)
            {
                return BadRequest("Invalid data.");
            }

            await _mediator.Send(new DeleteFmeaAttachmentCommand()
            {
                FmeaAttachmentId = dto.FmeaAttachmentId
            });

            return Ok();


        }
    }
}
