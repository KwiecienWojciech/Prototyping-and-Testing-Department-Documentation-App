using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrototypingAndTestingRotoDST.Application.Users.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces
{
    public interface IUserAccountService
    {
        Task<bool> AssignUserBusinessRoleAsync(string userId, string businessRoleName);
        Task<bool> AssignUserRoleAsync(string userId, string role);
        Task<bool> DeleteUserAsync(string userId);
        Task<List<UserDto>> GetAllUsersAsync();
    }
}
