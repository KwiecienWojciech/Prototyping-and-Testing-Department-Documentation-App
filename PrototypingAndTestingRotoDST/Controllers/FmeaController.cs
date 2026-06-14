using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Commands.CreateFmea;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Commands.DeleteFmea;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Commands.UpdateFmea;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Commands.DeleteObservation;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Commands.UpdateObservation;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Observations.Commands;

namespace PrototypingAndTestingRotoDST.Controllers
{
    [Route("Fmea")]
    public class FmeaController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public FmeaController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpPost("Add")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add([FromForm] CreateFmeaDto dto)
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Invalid observation data.");

            var command = _mapper.Map<CreateFmeaCommand>(dto);
            var createdFmea = await _mediator.Send(command);


            return Json(createdFmea); 
        }

        [HttpPost("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromBody] DeleteFmeaDto dto)
        {
            if (dto == null || dto.FmeaId <= 0)
                return BadRequest("Invalid observation ID.");

            try
            {
                await _mediator.Send(new DeleteFmeaCommand
                {
                    FmeaId = dto.FmeaId
                });

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error while deleting fmea: {ex.Message}");
            }
        }

        [HttpPost("Update")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update([FromBody] UpdateFmeaDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new UpdateFmeaCommand { Dto = dto };
            var updatedFmeaDto = await _mediator.Send(command);

            return Ok(updatedFmeaDto);
        }
    }
}
