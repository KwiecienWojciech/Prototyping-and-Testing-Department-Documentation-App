using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Users.Commands.AssignUserRole
{
    public class AssignUserRoleCommand : IRequest<Unit>
    {
        public string UserId { get; set; }
        public string NewRole { get; set; }
    }
}
