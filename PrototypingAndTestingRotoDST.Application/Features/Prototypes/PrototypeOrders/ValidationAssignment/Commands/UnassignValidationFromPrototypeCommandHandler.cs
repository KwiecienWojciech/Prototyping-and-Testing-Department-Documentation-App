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
    public class UnassignValidationFromPrototypeCommandHandler
        : IRequestHandler<UnassignValidationFromPrototypeCommand, Unit>
    {
        private readonly IApplicationDbContext _context;

        public UnassignValidationFromPrototypeCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(UnassignValidationFromPrototypeCommand request, CancellationToken ct)
        {
            // Load TestOrder
            var testOrder = await _context.TestOrders
                .FirstOrDefaultAsync(t => t.Id == request.TestOrderId, ct)
                ?? throw new KeyNotFoundException($"TestOrder {request.TestOrderId} not found.");

            // Ensure the TestOrder belongs to the given PrototypeOrder
            if (testOrder.PrototypeOrderId != request.PrototypeOrderId)
                throw new InvalidOperationException("This validation is not assigned to the given prototype.");

            // (Optional) authorization guard similar to Edit rules
            // var prototype = await _context.PrototypeOrders.FirstOrDefaultAsync(p => p.Id == request.PrototypeOrderId, ct)
            //                 ?? throw new KeyNotFoundException($"PrototypeOrder {request.PrototypeOrderId} not found.");
            // bool canEdit = prototype.CreatorEmail == request.ActingUserEmail || request.IsAdmin;
            // if (!canEdit) throw new UnauthorizedAccessException("Not allowed to unassign validations.");

            // Unassign
            testOrder.PrototypeOrderId = null;
            await _context.SaveChangesAsync(ct);

            return Unit.Value;
        }
    }
}
