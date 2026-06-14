using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using PrototypingAndTestingRotoDST.Domain.Entities.Users;

namespace PrototypingAndTestingRotoDST.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public BusinessRole? BusinessRole { get; set; }

        public int? BusinessRoleId { get; set; }
    }
}

