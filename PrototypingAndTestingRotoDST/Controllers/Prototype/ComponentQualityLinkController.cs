using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ComponentQualityLinks.Commands.Create;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ComponentQualityLinks.Commands.Delete;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ComponentQualityLinks.Dtos;

namespace PrototypingAndTestingRotoDST.Controllers.Prototype
{
    [Authorize]
    [Route("ComponentQualityLinks")]
    public class ComponentQualityLinksController : Controller
    {
        private readonly IMediator _mediator;

        public ComponentQualityLinksController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        [ProducesResponseType(typeof(ComponentQualityLinkDto), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create(ComponentQualityLinkCommand command)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var dto = await _mediator.Send(command);
            return Json(dto);
        }

        [HttpPost("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromBody] DeleteComponentQualityLinkDto dto)
        {
            if (dto == null || dto.Id <= 0)
                return BadRequest("Invalid link ID.");

            await _mediator.Send(new DeleteComponentQualityLinkCommand { Id = dto.Id });
            return Ok();
        }

    }
}
