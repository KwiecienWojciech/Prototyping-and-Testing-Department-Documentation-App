using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using PrototypingAndTestingRotoDST.Infrastructure.Identity;

public class ResponsiblePeopleService : IResponsiblePeopleService
{
    private readonly IApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ResponsiblePeopleService(IApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    private string GenerateFullName(string email)
    {
        // Parsuje np. wojciech.kwiecien@rotofrank.com -> Wojciech Kwiecień
        var namePart = email.Split('@')[0];
        var parts = namePart.Split('.');
        if (parts.Length == 2)
        {
            string firstName = char.ToUpper(parts[0][0]) + parts[0].Substring(1).ToLower();
            string lastName = char.ToUpper(parts[1][0]) + parts[1].Substring(1).ToLower();
            return $"{firstName} {lastName}";
        }
        return email;
    }

    public async Task EnsureResponsiblePeopleExistAsync(IEnumerable<string> userIds, CancellationToken cancellationToken = default)
    {
        foreach (var userId in userIds.Distinct())
        {
            var exists = await _context.ResponsiblePeople.AnyAsync(rp => rp.UserId == userId, cancellationToken);
            if (!exists)
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null) continue;
                var responsiblePerson = new ResponsiblePerson
                {
                    FullName = GenerateFullName(user.Email), // Użyj generowania nazwiska
                    Email = user.Email,
                    UserId = user.Id
                };
                _context.ResponsiblePeople.Add(responsiblePerson);
            }
        }
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateResponsiblePeopleForTestOrderAsync(int testOrderId, List<string> userIds, CancellationToken cancellationToken = default)
    {
        // Upewnij się, że wszyscy ResponsiblePerson istnieją
        await EnsureResponsiblePeopleExistAsync(userIds, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
