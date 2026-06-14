using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

namespace PrototypingAndTestingRotoDST.Application.Features.Users.Commands.AssignUserBusinessRole
{
    public class AssignUserBusinessRoleCommandHandler : IRequestHandler<AssignUserBusinessRoleCommand, Unit>
    {
        private readonly IUserAccountService _userAccountService;

        public AssignUserBusinessRoleCommandHandler(IUserAccountService userAccountService)
        {
            _userAccountService = userAccountService;
        }

        public async Task<Unit> Handle(AssignUserBusinessRoleCommand request, CancellationToken cancellationToken)
        {
            var result = await _userAccountService.AssignUserBusinessRoleAsync(request.UserId, request.NewBusinessRole);

            if (!result)
            {
                // Możesz też rzucić własny wyjątek np. AssignUserBusinessRoleException
                throw new Exception("Failed to assign business role to the user.");
            }

            return Unit.Value;
        }
    }
}
