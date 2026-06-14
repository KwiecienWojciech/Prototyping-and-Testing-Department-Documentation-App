using System.Security.Claims;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces
{
    public interface IUserSynchronizationService
    {
        // Ensures that an ApplicationUser exists for the given Entra ID principal.
        // If the user does not exist, it will be created and assigned proper roles.
        Task EnsureUserExistsAsync(ClaimsPrincipal principal);
    }
}
