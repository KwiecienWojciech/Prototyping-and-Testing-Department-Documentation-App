using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Commands.CreateRevision;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services.Prototypes
{
    public class PrototypeRevisionService : IPrototypeRevisionService
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<PrototypeRevisionService> _logger;

        public PrototypeRevisionService(
            IApplicationDbContext context,
            IMapper mapper,
            ILogger<PrototypeRevisionService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PrototypeRevisionDto> CreateRevisionAsync(CreatePrototypeRevisionCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "SERVICE: Creating new prototype revision. PrototypeOrderId={PrototypeOrderId}, Name={Name}",
                request.PrototypeOrderId,
                request.Name);

            var prototypeRevision = new PrototypeRevision
            {
                Name = request.Name,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow,
                PrototypeOrderId = request.PrototypeOrderId
            };

            _context.PrototypeRevisions.Add(prototypeRevision);
            var saved = await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("SERVICE: Prototype revision created. Id={Id}, SaveChanges result={Saved}",
                prototypeRevision.Id, saved);

            return _mapper.Map<PrototypeRevisionDto>(prototypeRevision);
        }

        public async Task DeleteRevisionAsync(int revisionId, CancellationToken cancellationToken)
        {
            _logger.LogWarning("SERVICE: Looking for prototype revision to delete. Id = {Id}", revisionId);
            Console.WriteLine($"[SERVICE] Looking for revision ID = {revisionId}");

            var prototypeRevision = await _context.PrototypeRevisions
                .FirstOrDefaultAsync(r => r.Id == revisionId, cancellationToken);

            if (prototypeRevision == null)
            {
                _logger.LogError("SERVICE: Prototype revision NOT FOUND. Id = {Id}", revisionId);
                Console.WriteLine($"[SERVICE] NOT FOUND revision ID = {revisionId}");
                return;
            }

            _logger.LogWarning("SERVICE: Prototype revision FOUND. Id = {Id}. Deleting...", revisionId);
            Console.WriteLine($"[SERVICE] FOUND revision ID = {revisionId}, deleting...");

            _context.PrototypeRevisions.Remove(prototypeRevision);
            var saved = await _context.SaveChangesAsync(cancellationToken);

            _logger.LogWarning("SERVICE: Delete completed. SaveChanges result = {Saved}", saved);
            Console.WriteLine($"[SERVICE] SaveChanges result = {saved}");
        }
    }
}
