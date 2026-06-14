using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

namespace PrototypingAndTestingRotoDST.Application.TestOrders.Commands.DeleteTestOrder
{
    public class DeleteTestOrderCommandHandler : IRequestHandler<DeleteTestOrderCommand, Unit>
    {
        private readonly IApplicationDbContext _context;
        private readonly ITestOrderService _testOrderService;

        public DeleteTestOrderCommandHandler(
            IApplicationDbContext context,
            ITestOrderService testOrderService)
        {
            _context = context;
            _testOrderService = testOrderService;
        }

        public async Task<Unit> Handle(DeleteTestOrderCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.TestOrders
                .FirstOrDefaultAsync(to => to.Id == request.Id, cancellationToken);

            if (entity == null)
                throw new Exception("Test order not found");

            _testOrderService.RemoveTestOrder(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
