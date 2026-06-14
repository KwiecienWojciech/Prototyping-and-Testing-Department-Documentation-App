// Infrastructure/Identity/CurrentUserService.cs
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? Email =>
        _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email)
        ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("emails") // Azure AD sometimes
        ?? _httpContextAccessor.HttpContext?.User?.Identity?.Name; // fallback
}
