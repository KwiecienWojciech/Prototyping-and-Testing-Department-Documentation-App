using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Queries
{
    public class GetProcessQualityAttachmentForDownloadHandler
        : IRequestHandler<GetProcessQualityAttachmentForDownloadQuery, ProcessQualityAttachmentDownloadVm?>
    {
        private readonly IApplicationDbContext _context;

        public GetProcessQualityAttachmentForDownloadHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ProcessQualityAttachmentDownloadVm?> Handle(
            GetProcessQualityAttachmentForDownloadQuery request,
            CancellationToken cancellationToken)
        {
            var entity = await _context.ProcessQualityAttachments
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (entity == null)
                return null;

            return new ProcessQualityAttachmentDownloadVm
            {
                FileName = entity.FileName,
                BlobUri = entity.BlobUri
            };
        }
    }
}
