using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Queries
{
    public class GetProductQualityAttachmentForDownloadQuery : IRequest<ProductQualityAttachmentDownloadVm>
    {
        public int Id { get; set; }
    }

    public class ProductQualityAttachmentDownloadVm
    {
        public required string FileName { get; set; }
        public required string BlobUri { get; set; }
    }
}
