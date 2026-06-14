using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.TestOrders.Commands.DeleteTestOrder;

namespace PrototypingAndTestingRotoDST.Application.Features.Users.Commands.DeleteUser
{
    public class DeleteUserCommand : IRequest<Unit>
    {
        public string UserId { get; set; }
    }
}
