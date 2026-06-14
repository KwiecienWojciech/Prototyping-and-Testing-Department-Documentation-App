using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.TestOrders.Commands.CreateTestOrder;

public class CreateTestOrderCommandHandler : IRequestHandler<CreateTestOrderCommand, int>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly ITestOrderService _testOrderService;
    private readonly IOwnerService _ownerService;

    public CreateTestOrderCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        ITestOrderService testOrderService,
        IOwnerService ownerService)
    {
        _context = context;
        _currentUser = currentUser;
        _testOrderService = testOrderService;
        _ownerService = ownerService;
    }

    public async Task<int> Handle(CreateTestOrderCommand request, CancellationToken cancellationToken)
    {
        // // Get current user email from current user service
        var email = _currentUser.Email;

        // // Create test order
        var entity = _testOrderService.CreateTestOrder(request.Dto, email);

        _context.TestOrders.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        // // Assign owner (logged in user as owner for this test order)
        if (!string.IsNullOrEmpty(email))
        {
            await _ownerService.AssignOwnerToTestOrderAsync(entity.Id, email, cancellationToken);
        }

        return entity.Id;
    }
}
