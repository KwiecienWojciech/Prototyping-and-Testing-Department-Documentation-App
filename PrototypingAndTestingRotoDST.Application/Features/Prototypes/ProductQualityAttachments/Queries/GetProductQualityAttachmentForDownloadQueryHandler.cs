using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Queries
{
    public class GetProductQualityAttachmentForDownloadHandler
        : IRequestHandler<GetProductQualityAttachmentForDownloadQuery, ProductQualityAttachmentDownloadVm?>
    {
        private readonly IApplicationDbContext _context;

        public GetProductQualityAttachmentForDownloadHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ProductQualityAttachmentDownloadVm?> Handle(
            GetProductQualityAttachmentForDownloadQuery request,
            CancellationToken cancellationToken)
        {
            var entity = await _context.ProductQualityAttachments
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (entity == null)
                return null;

            return new ProductQualityAttachmentDownloadVm
            {
                FileName = entity.FileName,
                BlobUri = entity.BlobUri
            };
        }
    }
}
