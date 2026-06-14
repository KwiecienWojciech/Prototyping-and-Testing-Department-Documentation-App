using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PrototypingAndTestingRotoDST.Infrastructure.Identity;

namespace PrototypingAndTestingRotoDST.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<LogoutModel> _logger;
        private readonly IConfiguration _configuration;

        public LogoutModel(
            SignInManager<ApplicationUser> signInManager,
            ILogger<LogoutModel> logger,
            IConfiguration configuration)
        {
            _signInManager = signInManager;
            _logger = logger;
            _configuration = configuration;
        }

        public IActionResult OnGet()
        {
            // // Just render the "Logged out" page
            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            var useEntraId = _configuration.GetValue<bool>("Authentication:UseEntraId");

            if (useEntraId)
            {
                // ===== ENTRA ID =====
                // Wylogowujemy TYLKO z aplikacji:
                // - czyścimy lokalne cookie
                // - NIE wylogowujemy globalnie z konta Microsoft (brak ekranu wyboru konta)

                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                _logger.LogInformation("User logged out from application (Entra local cookie only).");

                // Przekierowanie na stronę "You have been successfully logged out"
                return RedirectToPage("/Account/Logout", new { area = "Identity" });
            }
            else
            {
                // ===== ASP.NET Identity =====
                await _signInManager.SignOutAsync();
                _logger.LogInformation("User logged out via ASP.NET Identity.");

                return RedirectToPage("/Account/Logout", new { area = "Identity" });
            }
        }
    }
}
