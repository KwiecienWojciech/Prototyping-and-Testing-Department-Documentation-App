using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Commands.DeleteObservation;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Commands.UpdateObservation;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Commands.CreateTestingLaerningCard;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Commands.DeleteTestingLearningCard;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Commands.UpdateTestingLearningCard;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Dtos;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;


namespace PrototypingAndTestingRotoDST.Controllers
{
    [Route("TestingLearningCard")]
    [Authorize]
    public class TestingLearningCardController : Controller
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUser;

        public TestingLearningCardController(IMediator mediator, ICurrentUserService currentUser)
        {
            _mediator = mediator;
            _currentUser = currentUser;
        }

        [HttpPost("Add")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int testOrderId)
        {
            var userEmail = _currentUser.Email;

            var command = new CreateTestingLearningCardCommand
            {
                TestOrderId = testOrderId,
                CardCreator = FormatNameFromEmail(userEmail)
            };

            var result = await _mediator.Send(command);
            return PartialView("Partials/_TestingLearningCardItem", result);
        }

        [HttpPost("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromBody] DeleteTestingLearningCardDto dto)
        {
            if (dto == null || dto.TestingLearningCardId <= 0)
                return BadRequest("Invalid observation ID.");

            try
            {
                await _mediator.Send(new DeleteTestingLearningCardCommand
                {
                    TestingLearningCardId = dto.TestingLearningCardId
                });

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error while deleting Testing and LEarning Card: {ex.Message}");
            }
        }

        [HttpPost("Update")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update([FromBody] UpdateTestingLearningCardDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new UpdateTestingLearningCardCommand { Dto = dto };
            var updateTEstingLearningCardDto = await _mediator.Send(command);

            // Zwróć zaktualizowany obiekt, aby front-end mógł odświeżyć dane
            return Ok(updateTEstingLearningCardDto);
        }
        private string FormatNameFromEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return "Unknown";

            var parts = email.Split('@')[0].Split('.');
            if (parts.Length != 2)
                return email;

            var firstName = char.ToUpper(parts[0][0]) + parts[0][1..].ToLower();
            var lastName = char.ToUpper(parts[1][0]) + parts[1][1..].ToLower();

            return $"{firstName} {lastName}";
        }
    }
}
