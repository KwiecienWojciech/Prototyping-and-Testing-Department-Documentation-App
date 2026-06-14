using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MediatR;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;
using PrototypingAndTestingRotoDST.Application.TestOrders.Queries.GetAllTestOrders;
using PrototypingAndTestingRotoDST.Application.TestOrders.Commands.CreateTestOrder;
using PrototypingAndTestingRotoDST.Application.TestOrders.Commands.DeleteTestOrder;
using PrototypingAndTestingRotoDST.Application.TestOrders.Commands.UpdateTestOrder;
using PrototypingAndTestingRotoDST.Infrastructure.Persistence;
using AutoMapper;
using QRCoder;
using Microsoft.AspNetCore.Authorization;
using System.Drawing;
using System.Drawing.Imaging;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.TestOrders.Dtos;

namespace PrototypingAndTestingRotoDST.Controllers
{
    public class TestOrdersController : Controller
    {
        private readonly IMediator _mediator;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IQrCodeService _qrCodeService;
        private readonly ICurrentUserService _currentUser;

        public TestOrdersController(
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

        public async Task<IActionResult> Index()
        {
            ViewBag.Projects = await _context.Projects
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Name
                })
                .ToListAsync();

            var testOrders = await _mediator.Send(new GetAllTestOrdersQuery());
            return View(testOrders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTestOrderDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Projects = await _context.Projects
                    .Select(p => new SelectListItem
                    {
                        Value = p.Id.ToString(),
                        Text = p.Name
                    })
                    .ToListAsync();

                var testOrders = await _mediator.Send(new GetAllTestOrdersQuery());
                return View("Index", testOrders);
            }

            await _mediator.Send(new CreateTestOrderCommand(dto));
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteTestOrderCommand(id));
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetDetails(int id)
        {
            var result = await _mediator.Send(new GetTestOrderByIdQuery(id));
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            // Fetch dto
            var dto = await _mediator.Send(new GetTestOrderByIdQuery(id));
            if (dto == null)
                return NotFound(); // 404 if not found

            // Map to Update DTO
            var updateDto = _mapper.Map<UpdateTestOrderDto>(dto);

            // Load sensor data
            updateDto.SensorData = await _mediator.Send(new GetSensorDataByOrderIdQuery(dto.Id.ToString()));

            // Prepare users lists for selects
            var allUsers = await _context.Users
                .Select(u => new SelectListItem
                {
                    Value = u.Id,
                    Text = FormatFullName(u.Email) + " (" + u.Email + ")"
                })
                .ToListAsync();

            ViewBag.AllUsers = allUsers;
            ViewBag.AllOwners = allUsers;
            ViewBag.AllCreators = allUsers;

            // Preselect Owners
            updateDto.SelectedOwnerIds = await _context.TestOrderOwners
                .Where(x => x.TestOrderId == updateDto.Id)
                .Select(x => x.Owner.UserId)
                .ToListAsync();

            // Preselect Creator based on CreatorEmail
            var creatorUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == updateDto.CreatorEmail);
            if (creatorUser != null)
            {
                updateDto.SelectedCreatorId = creatorUser.Id;
            }

            // ViewBags used by the view
            var isAdmin = User.IsInRole("Admin");
            ViewBag.IsAdmin = isAdmin;
            ViewBag.Priority = dto.Priority;
            ViewBag.TestOrderStatus = dto.TestOrderStatus;
            ViewBag.ProjectName = dto.ProjectName;

            // Projects (list + JSON with CostCenter)
            var projectList = await _context.Projects
                .Select(p => new
                {
                    Id = p.Id,
                    Name = p.Name,
                    CostCenter = p.CostCenter
                }).ToListAsync();

            ViewBag.Projects = new SelectList(projectList, "Id", "Name", updateDto.ProjectId);
            ViewBag.ProjectsJson = System.Text.Json.JsonSerializer.Serialize(projectList);

            // Prototypes for assignment
            var allPrototypes = await _context.PrototypeOrders
                .Select(po => new { po.Id, po.Name })
                .ToListAsync();
            ViewBag.AllPrototypes = allPrototypes;

            return View(updateDto);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateTestOrderDto dto)
        {
            // Keep role-based field restrictions inside the handler if any
            var isAdmin = User.IsInRole("Admin");
            var currentUserEmail = _currentUser.Email ?? string.Empty;

            // Map SelectedCreatorId -> CreatorEmail
            if (!string.IsNullOrEmpty(dto.SelectedCreatorId))
            {
                var creatorUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == dto.SelectedCreatorId);
                if (creatorUser != null)
                {
                    dto.CreatorEmail = creatorUser.Email;
                }
            }

            if (!ModelState.IsValid)
            {
                // Rebuild ViewBags on validation error
                ViewBag.IsAdmin = isAdmin;
                ViewBag.Projects = new SelectList(await _context.Projects.ToListAsync(), "Id", "Name", dto.ProjectId);
                ViewBag.ProjectName = (await _context.Projects.FindAsync(dto.ProjectId))?.Name;
                ViewBag.Priority = dto.Priority;
                ViewBag.TestOrderStatus = dto.TestOrderStatus;

                var allUsers = await _context.Users
                    .Select(u => new SelectListItem
                    {
                        Value = u.Id,
                        Text = u.UserName + " (" + u.Email + ")"
                    })
                    .ToListAsync();

                ViewBag.AllUsers = allUsers;
                ViewBag.AllOwners = allUsers;
                ViewBag.AllCreators = allUsers;

                var allPrototypes = await _context.PrototypeOrders
                    .Select(po => new { po.Id, po.Name })
                    .ToListAsync();
                ViewBag.AllPrototypes = allPrototypes;

                return View(dto);
            }

            // Everyone can submit; handler decides what fields they can truly change
            var command = new UpdateTestOrderCommand(dto, currentUserEmail, isAdmin);
            await _mediator.Send(command);
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> DownloadQrCode(int id)
        {
            var testOrder = await _context.TestOrders.FindAsync(id);
            if (testOrder == null)
                return NotFound();

            string testOrderName = testOrder.Name ?? "Unnamed";
            var qrUrl = Url.Action("AccessViaQr", "TestOrders", new { id }, Request.Scheme);
            var qrBytes = await _qrCodeService.GenerateLabeledQrCodeAsync(id, testOrderName, qrUrl);

            return File(qrBytes, "image/png", $"qr_testorder_{id}.png");
        }

        [Authorize]
        public async Task<IActionResult> AccessViaQr(int id)
        {
            // Always allow authenticated users to jump straight to Edit
            var testOrder = await _context.TestOrders.FindAsync(id);
            if (testOrder == null)
                return NotFound();

            return RedirectToAction("Edit", new { id });
        }


        private static string FormatFullName(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                return email;

            var localPart = email.Split('@')[0];
            var parts = localPart.Split('.');
            if (parts.Length != 2)
                return email;

            var firstName = char.ToUpper(parts[0][0]) + parts[0].Substring(1).ToLower();
            var lastName = char.ToUpper(parts[1][0]) + parts[1].Substring(1).ToLower();
            return $"{firstName} {lastName}";
        }
    }
}
