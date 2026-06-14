using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Commands.UpdateObservation;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Commands.Create;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Commands.Delete;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Commands.Update;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Dtos;

namespace PrototypingAndTestingRotoDST.Controllers.Prototype
{
    [Route("PrototypeGeneralObservations")] 
    public class PrototypeGeneralObservationsController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public PrototypeGeneralObservationsController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpPost("Add")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add([FromForm] CreateGeneralObservationDto dto)
        {
            try
            {
                if (!ModelState.IsValid || string.IsNullOrWhiteSpace(dto.Name))
                    return BadRequest("Invalid general observation data.");

                var command = _mapper.Map<CreateGeneralObservationCommand>(dto);
                var created = await _mediator.Send(command);
                return Json(created);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromBody] DeleteGeneralObservationDto dto)
        {
            if (dto == null || dto.Id <= 0 || dto.PrototypeOrderId <= 0)
                return BadRequest("Invalid observation ID.");

            await _mediator.Send(new DeleteGeneralObservationCommand(dto.Id, dto.PrototypeOrderId));
            return Ok();
        }

        [HttpPost("Update")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update([FromBody] UpdateGeneralObservationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new UpdateGeneralObservationCommand { Dto = dto };
            var updatedGeneralObservationDto = await _mediator.Send(command);

            // Zwróć zaktualizowany obiekt, aby front-end mógł odświeżyć dane
            return Ok(updatedGeneralObservationDto);
        }
    }
}
