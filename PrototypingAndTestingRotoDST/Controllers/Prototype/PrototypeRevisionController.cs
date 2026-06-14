using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Commands.CreateRevision;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Commands.DeleteRevision;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Dtos;

namespace PrototypingAndTestingRotoDST.Controllers.Prototype
{
    [Route("PrototypeRevisions")]
    public class PrototypeRevisionController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly ILogger<PrototypeRevisionController> _logger;

        public PrototypeRevisionController(
            IMediator mediator,
            IMapper mapper,
            ILogger<PrototypeRevisionController> logger)
        {
            _mediator = mediator;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpPost("Add")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add([FromForm] CreatePrototypeRevisionDto dto)
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(dto.Name))
            {
                _logger.LogWarning("Add revision failed - invalid model. Name: {Name}", dto?.Name);
                return BadRequest("Invalid prototype revision data.");
            }

            var command = _mapper.Map<CreatePrototypeRevisionCommand>(dto);

            _logger.LogInformation("Creating new prototype revision. PrototypeOrderId={PrototypeOrderId}, Name={Name}",
                command.PrototypeOrderId, command.Name);

            var createdPrototypeRevision = await _mediator.Send(command);

            return Json(createdPrototypeRevision);
        }

        [HttpPost("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromForm] DeletePrototypeRevisionCommand command)
        {
            if (command.Id <= 0)
                return BadRequest("Invalid prototype revision id.");

            await _mediator.Send(command);
            return Ok();
        }

    }
}