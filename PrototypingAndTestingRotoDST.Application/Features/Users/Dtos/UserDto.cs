using System.Collections.Generic;

namespace PrototypingAndTestingRotoDST.Application.Users.Dtos
{
    public class UserDto
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public List<string> Roles { get; set; }
        public string? BusinessRoleName { get; set; }
    }
}
