using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ComponentQualityLinks.Commands.Create;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services.Prototypes
{
    public class ComponentQualityLinkService : IComponentQualityLinkService
    {
        private readonly IApplicationDbContext _db;

        public ComponentQualityLinkService(IApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<ComponentQualityLink> CreateAsync(ComponentQualityLink entity, CancellationToken ct)
        {
            await _db.ComponentQualityLinks.AddAsync(entity, ct);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            var entity = await _db.ComponentQualityLinks
                .FirstOrDefaultAsync(x => x.Id == id, ct);

            if (entity == null)
                throw new KeyNotFoundException($"ComponentQualityLink with Id={id} not found.");

            _db.ComponentQualityLinks.Remove(entity);
            await _db.SaveChangesAsync(ct);
        }
    }
}
