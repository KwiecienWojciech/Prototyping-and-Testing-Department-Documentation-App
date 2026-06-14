using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Features.Projects.Queries.GetAllProjects;
using PrototypingAndTestingRotoDST.Application.Features.Users.Commands.AssignUserBusinessRole;
using PrototypingAndTestingRotoDST.Application.Features.Users.Commands.DeleteUser;
using PrototypingAndTestingRotoDST.Application.Projects.Commands.CreateProject;
using PrototypingAndTestingRotoDST.Application.Projects.Commands.DeleteProject;
using PrototypingAndTestingRotoDST.Application.Projects.Queries.CheckIfProjectNameExists;
using PrototypingAndTestingRotoDST.Application.ResponsiblePeople.Commands.DeleteResponsiblePerson;
using PrototypingAndTestingRotoDST.Application.ResponsiblePeople.Queries.GetAllResponsiblePeople;
using PrototypingAndTestingRotoDST.Application.Users.Commands.AssignUserRole;
using PrototypingAndTestingRotoDST.Application.Users.Queries.GetAllUsers;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IMediator _mediator;
        private readonly AppDbContext _dbContext;

        public AdminController(IMediator mediator, AppDbContext dbContext)
        {
            _mediator = mediator;
            _dbContext = dbContext;
        }


        // Główna strona panelu admina
        public IActionResult Index()
        {
            return View();
        }

        // Lista użytkowników (dawne Index z UsersController)
        public async Task<IActionResult> Users()
        {
            var users = await _mediator.Send(new GetAllUsersQuery());

            // Pobierz wszystkie dostępne role biznesowe z bazy danych
            var businessRoles = await _dbContext.BusinessRoles
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Name
                })
                .ToListAsync();

            ViewBag.BusinessRoles = businessRoles;

            return View("Users", users);
        }


        [HttpPost]
        public async Task<IActionResult> AssignRole(string userId, string newRole)
        {
            await _mediator.Send(new AssignUserRoleCommand
            {
                UserId = userId,
                NewRole = newRole
            });

            return RedirectToAction(nameof(Users));
        }
        [HttpPost]
        public async Task<IActionResult> AssignBusinessRole(string userId, string newBusinessRole)
        {
            await _mediator.Send(new AssignUserBusinessRoleCommand
            {
                UserId = userId,
                NewBusinessRole = newBusinessRole
            });

            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("User ID is required.");

            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            // Zapobiegaj usunięciu samego siebie
            if (currentUserId == id)
            {
                ModelState.AddModelError(string.Empty, "You cannot delete your own account.");
                var users = await _mediator.Send(new GetAllUsersQuery());
                return View("Users", users);
            }

            try
            {
                await _mediator.Send(new DeleteUserCommand { UserId = id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error deleting user: {ex.Message}");
                var users = await _mediator.Send(new GetAllUsersQuery());
                return View("Users", users);
            }

            return RedirectToAction(nameof(Users));
        }

        public async Task<IActionResult> Projects()
        {
            var projects = await _mediator.Send(new GetAllProjectsQuery());
            return View("Projects", projects); // Widok: Views/Admin/Projects.cshtml
        }


        [HttpPost]
        public async Task<IActionResult> CreateProject(CreateProjectCommand command)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Name"] = command.Name;
                ViewData["CostCenter"] = command.CostCenter;

                var projects = await _mediator.Send(new GetAllProjectsQuery());
                return View("Projects", projects);
            }

            await _mediator.Send(command);
            TempData["Success"] = "Project added successfully.";
            return RedirectToAction(nameof(Projects));
        }


        [HttpPost]
        public async Task<IActionResult> DeleteProject(int id)
        {
            await _mediator.Send(new DeleteProjectCommand { Id = id });
            return RedirectToAction(nameof(Projects));
        }

        [HttpGet]
        public async Task<IActionResult> CheckProjectName(string name)
        {
            var exists = await _mediator.Send(new CheckIfProjectNameExistsQuery { Name = name });
            return Json(new { exists });
        }

        [HttpGet]
        public async Task<IActionResult> ResponsiblePeople()
        {
            var people = await _mediator.Send(new GetAllResponsiblePeopleQuery());
            var users = await _mediator.Send(new GetAllUsersQuery());

            var usedEmails = people.Select(p => p.Email).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var availableUsers = users.Where(u => !usedEmails.Contains(u.Email)).ToList();

            ViewBag.Users = availableUsers;
            return View("ResponsiblePeople", people);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteResponsiblePerson(int id)
        {
            await _mediator.Send(new DeleteResponsiblePersonCommand { Id = id });
            TempData["Success"] = "Responsible person removed.";
            return RedirectToAction(nameof(ResponsiblePeople));
        }
    }
}
