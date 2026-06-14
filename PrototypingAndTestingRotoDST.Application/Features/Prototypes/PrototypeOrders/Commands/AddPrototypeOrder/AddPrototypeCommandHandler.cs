using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Commands.AddPrototypeOrder
{
    public class AddPrototypeCommandHandler : IRequestHandler<AddPrototypeCommand, int>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IPrototypeOrdersService _prototypeOrderService;
        private readonly IOwnerService _ownerService;

        public AddPrototypeCommandHandler(
            IApplicationDbContext context,
            ICurrentUserService currentUser,
            IPrototypeOrdersService prototypeOrderService,
            IOwnerService ownerService)
        {
            _context = context;
            _currentUser = currentUser;
            _prototypeOrderService = prototypeOrderService;
            _ownerService = ownerService;
        }

        public async Task<int> Handle(AddPrototypeCommand request, CancellationToken cancellationToken)
        {
            // // Get current user email from current user service
            var email = _currentUser.Email;

            // // Create prototype order
            var entity = _prototypeOrderService.CreateTestOrder(request.Dto, email);

            _context.PrototypeOrders.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            //// // Optionally assign owner (uncomment if needed)
            //if (!string.IsNullOrEmpty(email))
            //{
            //    await _ownerService.AssignOwnerToTestOrderAsync(entity.Id, email, cancellationToken);
            //}

            return entity.Id;
        }
    }
}
