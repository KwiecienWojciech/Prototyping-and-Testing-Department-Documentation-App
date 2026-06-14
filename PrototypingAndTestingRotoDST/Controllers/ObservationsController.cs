using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Commands.DeleteObservation;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Commands.UpdateObservation;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Observations.Commands;

namespace PrototypingAndTestingRotoDST.Controllers
{
    [Route("Observations")]
    public class ObservationsController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public ObservationsController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpPost("Add")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(CreateObservationDto dto)
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Invalid observation data.");

            var command = _mapper.Map<CreateObservationCommand>(dto);
            var createdObs = await _mediator.Send(command);


            return Json(createdObs); // ✔️ zwracasz gotowy obiekt do frontu
        }

        // W pliku ObservationsController.cs
        [HttpPost("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromBody] DeleteObservationDto dto)
        {
            if (dto == null || dto.ObservationId <= 0)
                return BadRequest("Invalid observation ID.");

            try
            {
                await _mediator.Send(new DeleteObservationCommand
                {
                    ObservationId = dto.ObservationId
                });

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error while deleting observation: {ex.Message}");
            }
        }

        [HttpPost("Update")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update([FromBody] UpdateObservationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new UpdateObservationCommand { Dto = dto };
            var updatedObservationDto = await _mediator.Send(command);

            // Zwróć zaktualizowany obiekt, aby front-end mógł odświeżyć dane
            return Ok(updatedObservationDto);
        }
    }
}

