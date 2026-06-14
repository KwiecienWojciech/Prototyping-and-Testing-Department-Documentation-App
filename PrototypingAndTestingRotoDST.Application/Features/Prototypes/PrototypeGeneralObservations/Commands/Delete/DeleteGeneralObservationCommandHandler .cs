using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Commands.Delete
{
    public class DeleteGeneralObservationCommandHandler : IRequestHandler<DeleteGeneralObservationCommand, Unit>
    {
        private readonly IApplicationDbContext _context;

        public DeleteGeneralObservationCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DeleteGeneralObservationCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.PrototypeGeneralObservations
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.PrototypeOrderId == request.PrototypeOrderId, cancellationToken);

            if (entity == null) return Unit.Value; // idempotentnie

            _context.PrototypeGeneralObservations.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
