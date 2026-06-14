using MediatR;
using Microsoft.Extensions.Logging;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Commands.DeleteRevision
{
    public class DeletePrototypeRevisionCommandHandler : IRequestHandler<DeletePrototypeRevisionCommand, Unit>
    {
        private readonly IApplicationDbContext _context;
        private readonly IPrototypeRevisionService _prototypeRevisionService;
        private readonly ILogger<DeletePrototypeRevisionCommandHandler> _logger;

        public DeletePrototypeRevisionCommandHandler(
            IApplicationDbContext context,
            IPrototypeRevisionService prototypeRevisionService,
            ILogger<DeletePrototypeRevisionCommandHandler> logger)
        {
            _context = context;
            _prototypeRevisionService = prototypeRevisionService;
            _logger = logger;
        }

        public async Task<Unit> Handle(DeletePrototypeRevisionCommand request, CancellationToken cancellationToken)
        {
            // Logging handler start
            _logger.LogWarning("HANDLER: Deleting prototype revision. Id = {Id}", request.Id);
            Console.WriteLine($"[HANDLER] Deleting revision ID = {request.Id}");

            await _prototypeRevisionService.DeleteRevisionAsync(request.Id, cancellationToken);

            _logger.LogInformation("HANDLER: DeletePrototypeRevisionCommand handled successfully. Id = {Id}", request.Id);

            return Unit.Value;
        }
    }
}
