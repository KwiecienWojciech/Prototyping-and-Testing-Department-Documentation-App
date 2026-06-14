using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Users.Dtos;
using PrototypingAndTestingRotoDST.Infrastructure.Identity;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services
{
    public class UserAccountService : IUserAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IApplicationDbContext _context;

        public UserAccountService(UserManager<ApplicationUser> userManager, IApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<bool> AssignUserBusinessRoleAsync(string userId, string businessRoleName)
        {
            // Get user by ID
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            // Try to parse the businessRoleName (coming from dropdown value) as int ID
            if (!int.TryParse(businessRoleName, out var roleId))
                return false;

            // Find the role by ID
            var role = await _context.BusinessRoles
                .FirstOrDefaultAsync(r => r.Id == roleId);

            if (role == null) return false;

            // Assign role ID to user
            user.BusinessRoleId = role.Id;

            // Save changes
            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }



        public async Task<bool> AssignUserRoleAsync(string userId, string role)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            var roles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, roles);
            await _userManager.AddToRoleAsync(user, role);
            return true;
        }

        public async Task<bool> DeleteUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded;
        }
        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            var users = await _userManager.Users
                .Include(u => u.BusinessRole) // <- dołączenie nawigacji
                .ToListAsync();

            var result = new List<UserDto>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                result.Add(new UserDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    Roles = roles.ToList(),
                    BusinessRoleName = user.BusinessRole?.Name // <- tutaj!
                });
            }

            return result;
        }

    }
}
