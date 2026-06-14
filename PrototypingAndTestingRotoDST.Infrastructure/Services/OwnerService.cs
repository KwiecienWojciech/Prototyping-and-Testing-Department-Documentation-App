using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using PrototypingAndTestingRotoDST.Infrastructure.Identity;

public class OwnerService : IOwnerService
{
    private readonly IApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public OwnerService(IApplicationDbContext context, UserManager<ApplicationUser> userManager)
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

    public async Task EnsureOwnersExistAsync(IEnumerable<string> userIds, CancellationToken cancellationToken = default)
    {
        foreach (var userId in userIds.Distinct())
        {
            var exists = await _context.Owners.AnyAsync(o => o.UserId == userId, cancellationToken);
            if (!exists)
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null) continue;
                var owner = new Owner
                {
                    FullName = GenerateFullName(user.Email),
                    Email = user.Email,
                    UserId = user.Id
                };
                _context.Owners.Add(owner);
            }
        }
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateOwnersForTestOrderAsync(int testOrderId, List<string> userIds, CancellationToken cancellationToken = default)
    {
        // Upewnij się, że wszyscy Owner istnieją
        await EnsureOwnersExistAsync(userIds, cancellationToken);

        // Usuń obecne powiązania
        var existingLinks = await _context.TestOrderOwners
            .Where(x => x.TestOrderId == testOrderId)
            .ToListAsync(cancellationToken);
        _context.TestOrderOwners.RemoveRange(existingLinks);

        // Dodaj nowe powiązania
        foreach (var userId in userIds.Distinct())
        {
            var owner = await _context.Owners
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
            if (owner == null) continue;

            _context.TestOrderOwners.Add(new TestOrderOwner
            {
                TestOrderId = testOrderId,
                OwnerId = owner.Id
            });
        }
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AssignOwnerToTestOrderAsync(int testOrderId, string userEmail, CancellationToken cancellationToken = default)
    {
        var owner = await _context.Owners.FirstOrDefaultAsync(o => o.Email == userEmail, cancellationToken);
        if (owner == null)
        {
            var user = await _userManager.FindByEmailAsync(userEmail);
            owner = new Owner
            {
                Email = userEmail,
                FullName = GenerateFullName(userEmail),
                UserId = user?.Id // fallback!
            };
            _context.Owners.Add(owner);
            await _context.SaveChangesAsync(cancellationToken);
        }

        var exists = await _context.TestOrderOwners
            .AnyAsync(to => to.TestOrderId == testOrderId && to.OwnerId == owner.Id, cancellationToken);

        if (!exists)
        {
            _context.TestOrderOwners.Add(new TestOrderOwner { TestOrderId = testOrderId, OwnerId = owner.Id });
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

}
