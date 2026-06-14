using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.ValidationAssignment.Commands
{
    public class AssignValidationToPrototypeCommandHandler
        : IRequestHandler<AssignValidationToPrototypeCommand, Unit>
    {
        private readonly IApplicationDbContext _context;

        public AssignValidationToPrototypeCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(AssignValidationToPrototypeCommand request, CancellationToken cancellationToken)
        {
            // Load Prototype
            var prototype = await _context.PrototypeOrders
                .FirstOrDefaultAsync(p => p.Id == request.PrototypeOrderId, cancellationToken)
                ?? throw new KeyNotFoundException($"PrototypeOrder {request.PrototypeOrderId} not found.");

            // (Optional) authorization guard: only Admin or creator can assign
            // If you want to enforce same rule as editing:
            // bool canEdit = prototype.CreatorEmail == request.ActingUserEmail || request.IsAdmin;
            // if (!canEdit) throw new UnauthorizedAccessException("Not allowed to assign validations to this prototype.");

            // Load TestOrder
            var testOrder = await _context.TestOrders
                .FirstOrDefaultAsync(t => t.Id == request.TestOrderId, cancellationToken)
                ?? throw new KeyNotFoundException($"TestOrder {request.TestOrderId} not found.");

            // Ensure not already assigned
            if (testOrder.PrototypeOrderId != null)
                throw new InvalidOperationException($"TestOrder {request.TestOrderId} is already assigned to PrototypeOrder {testOrder.PrototypeOrderId}.");

            // Assign
            testOrder.PrototypeOrderId = prototype.Id;

            await _context.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
