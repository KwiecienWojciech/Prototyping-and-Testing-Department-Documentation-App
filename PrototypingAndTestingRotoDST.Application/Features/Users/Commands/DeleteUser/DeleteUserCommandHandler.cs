using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Exceptions;

namespace PrototypingAndTestingRotoDST.Application.Features.Users.Commands.DeleteUser
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Unit>
    {
        private readonly IUserAccountService _userAccountService;

        public DeleteUserCommandHandler(IUserAccountService userAccountService)
        {
            _userAccountService = userAccountService;
        }

        public async Task<Unit> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var success = await _userAccountService.DeleteUserAsync(request.UserId);

            if (!success)
                throw new NotFoundException("User", request.UserId);

            return Unit.Value;
        }
    }
}
