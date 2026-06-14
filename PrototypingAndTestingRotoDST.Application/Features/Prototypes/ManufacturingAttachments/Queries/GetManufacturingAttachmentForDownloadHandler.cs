using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Queries
{
    public class GetManufacturingAttachmentForDownloadHandler
        : IRequestHandler<GetManufacturingAttachmentForDownloadQuery, ManufacturingAttachmentDownloadVm?>
    {
        private readonly IApplicationDbContext _context;

        public GetManufacturingAttachmentForDownloadHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ManufacturingAttachmentDownloadVm?> Handle(
            GetManufacturingAttachmentForDownloadQuery request,
            CancellationToken cancellationToken)
        {
            var entity = await _context.ManufacturingAttachments
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (entity == null)
                return null;

            return new ManufacturingAttachmentDownloadVm
            {
                FileName = entity.FileName,
                BlobUri = entity.BlobUri
            };
        }
    }
}
