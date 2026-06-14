using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.TestingCenterAttachments.Queries
{
    public class GetTestingCenterAttachmentForDownloadHandler
        : IRequestHandler<GetTestingCenterAttachmentForDownloadQuery, TestingCenterAttachmentDownloadVm?>
    {
        private readonly IApplicationDbContext _context;

        public GetTestingCenterAttachmentForDownloadHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TestingCenterAttachmentDownloadVm?> Handle(
            GetTestingCenterAttachmentForDownloadQuery request,
            CancellationToken cancellationToken)
        {
            var entity = await _context.TestingCenterAttachments
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (entity == null)
                return null;

            return new TestingCenterAttachmentDownloadVm
            {
                FileName = entity.FileName,
                BlobUri = entity.BlobUri
            };
        }
    }
}
