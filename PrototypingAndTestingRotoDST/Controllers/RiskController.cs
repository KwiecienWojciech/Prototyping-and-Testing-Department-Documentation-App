using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Commands;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Commands.Create;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Commands.Delete;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Commands.Update;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Dtos;

namespace PrototypingAndTestingRotoDST.Controllers
{
    [Route("Risks")]
    public class RisksController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public RisksController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpPost("Add")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add([FromForm] CreateRiskDto dto)
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(dto.RiskName))
                return BadRequest("Invalid risk data.");

            var command = _mapper.Map<CreateRiskCommand>(dto);
            var createdRisk = await _mediator.Send(command);

            return Json(createdRisk);
        }

        [HttpPost("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromBody] DeleteRiskCommand command)
        {
            if (command.RiskId <= 0)
                return BadRequest("Invalid risk id.");

            await _mediator.Send(command);
            return Ok();
        }


        [HttpPost("Update")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update([FromBody] UpdateRiskCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid data.");

            var updated = await _mediator.Send(command);

            return Json(updated);
        }


    }
}
