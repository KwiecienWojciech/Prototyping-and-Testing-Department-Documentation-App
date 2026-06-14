using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Commands.CreateBox;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Queries.GetAllBoxes;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Queries.GetBoxDetailsById;

namespace PrototypingAndTestingRotoDST.Controllers.Warehouse
{
    public class BoxController : Controller
    {
        private readonly IMediator _mediator;
        public BoxController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Boxes()
        {
            var boxes = await _mediator.Send(new GetAllBoxesQuery());
            return PartialView("~/Views/Warehouse/Partials/_BoxesPartial.cshtml", boxes);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBoxDto dto)
        {
            if (!ModelState.IsValid)
                return PartialView("~/Views/Warehouse/Partials/Modals/_AddBoxModal.cshtml", dto);

            await _mediator.Send(new CreateBoxCommand(dto));
            var boxes = await _mediator.Send(new GetAllBoxesQuery());
            return PartialView("~/Views/Warehouse/Partials/_BoxesPartial.cshtml", boxes);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var boxDetails = await _mediator.Send(new GetBoxDetailsByIdQuery(id));
            if (boxDetails == null)
            {
                return NotFound();
            }

            return Json(boxDetails);
        }
    }
}