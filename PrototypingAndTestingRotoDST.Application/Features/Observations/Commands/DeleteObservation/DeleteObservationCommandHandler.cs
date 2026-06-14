// Application/Features/Observations/Commands/DeleteObservation/DeleteObservationCommandHandler.cs
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

namespace PrototypingAndTestingRotoDST.Application.Features.Observations.Commands.DeleteObservation
{
    public class DeleteObservationCommandHandler : IRequestHandler<DeleteObservationCommand, Unit>
    {
        private readonly IApplicationDbContext _context;
        private readonly IObservationService _observationService;

        public DeleteObservationCommandHandler(IApplicationDbContext context, IObservationService observationService)
        {
            _context = context;
            _observationService = observationService;
        }

        public async Task<Unit> Handle(DeleteObservationCommand request, CancellationToken cancellationToken)
        {
            var observation = await _context.Observations
                .FirstOrDefaultAsync(a => a.Id == request.ObservationId, cancellationToken);

            if (observation == null)
                throw new Exception("Observation not found");

            _observationService.RemoveObservation(observation);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
