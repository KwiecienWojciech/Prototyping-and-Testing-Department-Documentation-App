using FluentValidation;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Exceptions;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Users.Commands.AssignUserRole
{
    public class AssignUserRoleCommandHandler : IRequestHandler<AssignUserRoleCommand, Unit>
    {
        private readonly IUserAccountService _userAccountService;

        public AssignUserRoleCommandHandler(IUserAccountService userAccountService)
        {
            _userAccountService = userAccountService;
        }

        public async Task<Unit> Handle(AssignUserRoleCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.NewRole))
                throw new ValidationException("Rola nie może być pusta.");

            var allowedRoles = new[] { "User", "Admin", "PortfolioOwner", "Customer", "Development", "Validation", "QA", "Management" };
            if (!allowedRoles.Contains(request.NewRole))
                throw new ValidationException($"Rola '{request.NewRole}' nie jest dozwolona.");

            var result = await _userAccountService.AssignUserRoleAsync(request.UserId, request.NewRole);
            if (!result)
                throw new NotFoundException("User", request.UserId);

            return Unit.Value;
        }
    }
}
