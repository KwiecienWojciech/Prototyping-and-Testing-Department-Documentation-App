using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Infrastructure.Identity;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services
{
    public class UserSynchronizationService : IUserSynchronizationService
    {
        // Entra ID group IDs
        private const string AdminGroupId = "36ef8b03-2f0a-4387-83e2-c159370d45eb";
        private const string UserGroupId = "f52c66a9-a844-441c-862c-da599ae78e37";

        // ASP.NET Identity role names
        private const string AdminRoleName = "Admin";
        private const string UserRoleName = "User";

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<UserSynchronizationService> _logger;

        public UserSynchronizationService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<UserSynchronizationService> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        public async Task EnsureUserExistsAsync(ClaimsPrincipal principal)
        {
            // Log all claims from Entra ID for debugging
            try
            {
                var allClaims = string.Join(
                    ", ",
                    principal.Claims.Select(c => $"{c.Type}={c.Value}"));

                _logger.LogInformation("Entra ID claims for incoming user: {Claims}", allClaims);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to log Entra ID claims.");
            }

            // Get email (preferred) or user principal name
            var email =
                principal.FindFirst(ClaimTypes.Email)?.Value ??
                principal.FindFirst("preferred_username")?.Value;

            if (string.IsNullOrWhiteSpace(email))
            {
                _logger.LogWarning("Cannot synchronize user from Entra ID: email not found in claims.");
                return;
            }

            // Try to find existing user by email
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                // Create new ApplicationUser record
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true // User is already verified by Entra ID
                };

                var createResult = await _userManager.CreateAsync(user);
                if (!createResult.Succeeded)
                {
                    _logger.LogError(
                        "Failed to create ApplicationUser for {Email}. Errors: {Errors}",
                        email,
                        string.Join(", ", createResult.Errors.Select(e => e.Description)));

                    return;
                }

                _logger.LogInformation("Created new ApplicationUser for {Email}.", email);
            }

            // Collect group IDs from "groups" claim
            var groupIds = principal.Claims
                .Where(c => c.Type == "groups")
                .Select(c => c.Value)
                .Distinct()
                .ToList();

            if (!groupIds.Any())
            {
                _logger.LogInformation(
                    "No Entra ID group claims found for user {Email}. Nothing to synchronize.",
                    email);
                return;
            }

            _logger.LogInformation(
                "Entra ID group IDs for user {Email}: {Groups}",
                email,
                string.Join(", ", groupIds));

            // Map group IDs to ASP.NET Identity role names
            var identityRolesToAssign = groupIds
                .Select(groupId =>
                {
                    if (string.Equals(groupId, AdminGroupId, StringComparison.OrdinalIgnoreCase))
                    {
                        return AdminRoleName;
                    }

                    if (string.Equals(groupId, UserGroupId, StringComparison.OrdinalIgnoreCase))
                    {
                        return UserRoleName;
                    }

                    // Unknown / unmapped group from Entra
                    _logger.LogDebug(
                        "Entra ID group {GroupId} has no mapping to ASP.NET Identity role. Skipping.",
                        groupId);

                    return null;
                })
                .Where(roleName => roleName != null)
                .Distinct()
                .ToList();

            if (!identityRolesToAssign.Any())
            {
                _logger.LogInformation(
                    "No mapped ASP.NET Identity roles for user {Email}. Nothing to synchronize.",
                    email);
                return;
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            _logger.LogInformation(
                "Current roles in ASP.NET Identity for user {Email}: {Roles}",
                email,
                string.Join(", ", currentRoles));

            // Assign roles in ASP.NET Identity (database)
            foreach (var roleName in identityRolesToAssign)
            {
                // Ensure role exists in ASP.NET Identity
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    _logger.LogInformation(
                        "ASP.NET Identity role {RoleName} does not exist. Creating...",
                        roleName);

                    var createRoleResult = await _roleManager.CreateAsync(new IdentityRole(roleName));
                    if (!createRoleResult.Succeeded)
                    {
                        _logger.LogError(
                            "Failed to create ASP.NET Identity role {RoleName}. Errors: {Errors}",
                            roleName,
                            string.Join(", ", createRoleResult.Errors.Select(e => e.Description)));
                        continue;
                    }
                }

                // Skip if user already has this role in DB
                if (currentRoles.Contains(roleName))
                {
                    _logger.LogInformation(
                        "User {Email} already has role {RoleName}. Skipping DB assignment.",
                        email,
                        roleName);
                    continue;
                }

                _logger.LogInformation(
                    "Trying to assign ASP.NET Identity role {RoleName} (mapped from Entra ID groups) to user {Email}.",
                    roleName,
                    email);

                var result = await _userManager.AddToRoleAsync(user, roleName);

                if (!result.Succeeded)
                {
                    _logger.LogError(
                        "Failed to add role {RoleName} to user {Email}. Errors: {Errors}",
                        roleName,
                        email,
                        string.Join(", ", result.Errors.Select(e => $"{e.Code}:{e.Description}")));
                }
                else
                {
                    _logger.LogInformation(
                        "Role {RoleName} successfully assigned to user {Email} in DB.",
                        roleName,
                        email);
                }
            }

            // Add role claims to current principal so User.IsInRole() works immediately
            var identity = principal.Identity as ClaimsIdentity;
            if (identity != null)
            {
                foreach (var roleName in identityRolesToAssign)
                {
                    // Add role claim only if it is not already present
                    if (!identity.Claims.Any(c => c.Type == ClaimTypes.Role && c.Value == roleName))
                    {
                        identity.AddClaim(new Claim(ClaimTypes.Role, roleName));
                        _logger.LogInformation(
                            "Added role claim {RoleName} to principal for user {Email}.",
                            roleName,
                            email);
                    }
                }
            }
            else
            {
                _logger.LogWarning(
                    "Could not cast principal.Identity to ClaimsIdentity for user {Email}. Role claims not added to principal.",
                    email);
            }
        }
    }
}
