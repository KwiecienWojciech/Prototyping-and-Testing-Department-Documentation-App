using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Queries.Download
{
    public class GetBomForDownloadHandler
        : IRequestHandler<GetBomForDownloadQuery, BomDownloadVm?>
    {
        private readonly IApplicationDbContext _context;

        public GetBomForDownloadHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<BomDownloadVm?> Handle(GetBomForDownloadQuery request, CancellationToken ct)
        {
            // Single BOM per prototype -> fetch by PrototypeOrderId
            var entity = await _context.BomAttachments
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.PrototypeOrderId == request.PrototypeOrderId, ct);

            if (entity == null)
                return null;

            return new BomDownloadVm
            {
                FileName = entity.FileName,
                BlobUri = entity.BlobUri
            };
        }
    }
}
