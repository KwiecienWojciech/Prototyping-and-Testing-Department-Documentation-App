using System.Diagnostics.Contracts;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Commands.CreateBox;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Queries.GetAllBoxes;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Items.Commands.CreateItem;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Items.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Items.Queries.GetAllItems;

namespace PrototypingAndTestingRotoDST.Controllers.Warehouse
{
    public class ItemController : Controller
    {
        private readonly IMediator _mediator;
        public ItemController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Items()
        {
            var items = await _mediator.Send(new GetAllItemsQuery());
            return PartialView("~/Views/Warehouse/Partials/_ItemsPartial.cshtml", items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateItemDto dto)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("~/Views/Warehouse/Partials/Modals/_AddItemModal.cshtml", dto);
            }

            await _mediator.Send(new CreateItemCommand(dto));
            var items = await _mediator.Send(new GetAllItemsQuery());
            return PartialView("~/Views/Warehouse/Partials/_ItemsPartial.cshtml", items);
        }



    }
}
