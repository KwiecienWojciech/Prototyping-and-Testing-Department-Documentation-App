using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Commands.AddPrototypeOrder;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Commands.DeletePrototypeOrder;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Commands.UpdatePrototypeOrder;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Queries.GetAllPrototypeOrders;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Queries.GetPagedPrototypeOrders;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Queries.GetPrototypeOrderById;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.ValidationAssignment.Commands;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.ValidationAssignment.Queries;
using PrototypingAndTestingRotoDST.Application.Projects.Commands.CreateProject;
using PrototypingAndTestingRotoDST.Application.TestOrders.Commands.CreateTestOrder;
using PrototypingAndTestingRotoDST.Application.TestOrders.Commands.DeleteTestOrder;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;
using PrototypingAndTestingRotoDST.Application.TestOrders.Queries.GetAllTestOrders;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes.Enums;

namespace PrototypingAndTestingRotoDST.Controllers.Prototypes
{
    public class PrototypeOrdersController : Controller
    {
        private readonly IMediator _mediator;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IQrCodeService _qrCodeService;
        private readonly ICurrentUserService _currentUser;

        public PrototypeOrdersController(
            IMediator mediator,
            AppDbContext context,
            IMapper mapper,
            IQrCodeService qrCodeService,
            ICurrentUserService currentUser)
        {
            _mediator = mediator;
            _context = context;
            _mapper = mapper;
            _qrCodeService = qrCodeService;
            _currentUser = currentUser;
        }

        //public async Task<IActionResult> Index()
        //{

        //    ViewBag.PrototypeTypes = Enum.GetValues(typeof(PrototypeType))
        //            .Cast<PrototypeType>()
        //            .Select(e => new SelectListItem
        //            {
        //                Value = e.ToString(),
        //                Text = e.ToString()
        //            }).ToList();
        //    var prototypeOrders = await _mediator.Send(new GetAllPrototypeOrdersQuery());
        //    return View(prototypeOrders);
        //}

        public async Task<IActionResult> Index(
    int page = 1,
    int pageSize = 10,
    string? productId = null,
    string? sortBy = null,
    bool sortDesc = false,
    CancellationToken ct = default)
        {
            ViewBag.ProductIdFilter = productId ?? string.Empty;
            ViewBag.SortBy = sortBy;
            ViewBag.SortDesc = sortDesc;

            var result = await _mediator.Send(new GetPagedPrototypeOrdersQuery
            {
                PageNumber = page,
                PageSize = pageSize,
                ProductIdFilter = productId,
                SortBy = sortBy,
                SortDescending = sortDesc
            }, ct);

            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
    AddPrototypeOrderDto dto,
    int page = 1,
    int pageSize = 10,
    string? productId = null,
    CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.PrototypeTypes = Enum.GetValues(typeof(PrototypeType))
                    .Cast<PrototypeType>()
                    .Select(e => new SelectListItem
                    {
                        Value = e.ToString(),
                        Text = e.ToString()
                    }).ToList();

                ViewData["FormModel"] = dto;
                ViewBag.OpenModal = true;
                ViewBag.ProductIdFilter = productId ?? string.Empty;

                var result = await _mediator.Send(new GetPagedPrototypeOrdersQuery
                {
                    PageNumber = page < 1 ? 1 : page,
                    PageSize = pageSize < 1 ? 10 : pageSize,
                    ProductIdFilter = productId
                }, ct);

                return View("Index", result);
            }

            await _mediator.Send(new AddPrototypeCommand(dto), ct);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetDetails(int id)
        {
            var result = await _mediator.Send(new GetPrototypeOrderByIdQuery(id));
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _mediator.Send(new GetPrototypeOrderByIdQuery(id));
            var currentUserEmail = _currentUser.Email;
            var isAdmin = User.IsInRole("Admin");


            //if (dto == null || (!isAdmin && dto.CreatorEmail != currentUserEmail))
            //    return Forbid();

            var updateDto = _mapper.Map<UpdatePrototypeOrderDto>(dto);


            ViewBag.IsAdmin = isAdmin;
            ViewBag.PrototypeTypes = Enum.GetValues(typeof(PrototypeType))
                .Cast<PrototypeType>()
                .Select(e => new SelectListItem
                {
                    Value = e.ToString(),
                    Text = e.ToString()
                }).ToList();

            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdatePrototypeOrderDto dto)
        {
            var isAdmin = User.IsInRole("Admin");
            var currentUserEmail = _currentUser.Email ?? string.Empty;


            if (!ModelState.IsValid)
            {
                ViewBag.IsAdmin = isAdmin;
                ViewBag.PrototypeTypes = Enum.GetValues(typeof(PrototypeType))
                    .Cast<PrototypeType>()
                    .Select(e => new SelectListItem
                    {
                        Value = e.ToString(),
                        Text = e.ToString()
                    }).ToList();

                return View(dto);
            }

            await _mediator.Send(new UpdatePrototypeOrderCommand(dto, currentUserEmail, isAdmin));
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeletePrototypeOrderCommand(id));
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> DownloadQrCode(int id)
        {
            var prototype = await _context.PrototypeOrders.FindAsync(id);
            if (prototype == null)
                return NotFound();

            var qrUrl = Url.Action("AccessViaQr", "PrototypeOrders", new { id }, Request.Scheme);

            var name = string.IsNullOrWhiteSpace(prototype.Name) ? "Unnamed" : prototype.Name.Trim();
            var productId = string.IsNullOrWhiteSpace(prototype.ProductId) ? "N/A" : prototype.ProductId.Trim();

            var qrBytes = await _qrCodeService.GenerateLabeledQrCodeWithProductIdAsync(productId, name, qrUrl);

            // budowanie nazwy pliku
            var safeName = string.Join("_", name.Split(Path.GetInvalidFileNameChars())); // usuwa niedozwolone znaki
            var fileName = $"QR_{productId}_{safeName}.png";

            return File(qrBytes, "image/png", fileName);
        }




        [Authorize]
        [HttpGet]
        public async Task<IActionResult> AccessViaQr(int id)
        {
            // Tak samo jak w TestOrders: zalogowany użytkownik trafia od razu do edycji
            var prototype = await _context.PrototypeOrders.FindAsync(id);
            if (prototype == null)
                return NotFound();

            return RedirectToAction("Edit", new { id });
        }

        [HttpGet]
        public async Task<IActionResult> GetAvailableValidations(CancellationToken ct)
        {
            var items = await _mediator.Send(new GetAvailableValidationsQuery(), ct);
            return Json(items);
        }

        public class AssignValidationRequest
        {
            public int PrototypeOrderId { get; set; }
            public int TestOrderId { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> AssignValidation([FromBody] AssignValidationRequest body, CancellationToken ct)
        {
            var currentUserEmail = _currentUser.Email ?? string.Empty;
            var isAdmin = User.IsInRole("Admin");

            var cmd = new AssignValidationToPrototypeCommand(
                body.PrototypeOrderId,
                body.TestOrderId,
                currentUserEmail,
                isAdmin);

            await _mediator.Send(cmd, ct);
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAssignedValidations(int prototypeOrderId, CancellationToken ct)
        {
            var items = await _mediator.Send(new GetAssignedValidationsQuery(prototypeOrderId), ct);
            return Json(items);
        }

        public class UnassignValidationRequest
        {
            public int PrototypeOrderId { get; set; }
            public int TestOrderId { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> UnassignValidation([FromBody] UnassignValidationRequest body, CancellationToken ct)
        {
            var currentUserEmail = _currentUser.Email ?? string.Empty;
            var isAdmin = User.IsInRole("Admin");

            await _mediator.Send(new UnassignValidationFromPrototypeCommand(
                body.PrototypeOrderId,
                body.TestOrderId,
                currentUserEmail,
                isAdmin
            ), ct);

            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetValidationDetails(int testOrderId, CancellationToken ct)
        {
            var dto = await _mediator.Send(new GetValidationDetailsQuery(testOrderId), ct);
            return PartialView("Partials/_ValidationDetailsPartial", dto);
        }
    }
}
