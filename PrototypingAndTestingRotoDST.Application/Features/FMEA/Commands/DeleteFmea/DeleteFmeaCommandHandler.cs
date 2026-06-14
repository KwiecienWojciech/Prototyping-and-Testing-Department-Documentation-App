using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Commands.DeleteObservation;

namespace PrototypingAndTestingRotoDST.Application.Features.FMEA.Commands.DeleteFmea
{
    public class DeleteFmeaCommandHandler : IRequestHandler<DeleteFmeaCommand, Unit>
    {
        private readonly IApplicationDbContext _context;
        private readonly IFmeaService _fmeaService;

        public DeleteFmeaCommandHandler(IApplicationDbContext context, IFmeaService fmeaService)
        {
            _context = context;
            _fmeaService = fmeaService;
        }

        public async Task<Unit> Handle(DeleteFmeaCommand request, CancellationToken cancellationToken)
        {
            var fmea = await _context.fmeas
                .FirstOrDefaultAsync(a => a.Id == request.FmeaId, cancellationToken);

            if (fmea == null)
                throw new Exception("Observation not found");

            _fmeaService.RemoveFmea(fmea);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
