using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.TestOrders.Commands.DeleteTestOrder;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Commands.DeletePrototypeOrder
{
    public class DeletePrototypeCommandHandler : IRequestHandler<DeletePrototypeOrderCommand, Unit>
    {
        private readonly IApplicationDbContext _context;
        private readonly IPrototypeOrdersService _prototypeOrderService;

        public DeletePrototypeCommandHandler(
            IApplicationDbContext context,
            IPrototypeOrdersService prototypeOrderService)
        {
            _context = context;
            _prototypeOrderService = prototypeOrderService;
        }

        public async Task<Unit> Handle(DeletePrototypeOrderCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.PrototypeOrders
                .FirstOrDefaultAsync(to => to.Id == request.Id, cancellationToken);

            if (entity == null)
                throw new Exception("Test order not found");

            _prototypeOrderService.RemovePrototypeOrder(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
