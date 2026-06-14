using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Users.Commands.AssignUserBusinessRole
{
    public class AssignUserBusinessRoleCommand : IRequest<Unit>
    {
        public string UserId { get; set; }
        public string NewBusinessRole { get; set; }
    }
}
