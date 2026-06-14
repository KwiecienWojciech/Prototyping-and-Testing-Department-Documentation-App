using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Features.FmeaLinks.Commands.CreateFmeaLink;
using PrototypingAndTestingRotoDST.Application.Features.FmeaLinks.Commands.DeleteFmeaLink;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Observations.Commands;

namespace PrototypingAndTestingRotoDST.Controllers
{
    [Route("FmeaLinks")]
    public class FmeaLinkController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public FmeaLinkController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddFmeaLink([FromBody] CreateFmeaLinkCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _mediator.Send(command);
            return Json(result);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteFmeaLink([FromBody] DeleteFmeaLinkCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _mediator.Send(command);
            return Ok();
        }

    }
}
