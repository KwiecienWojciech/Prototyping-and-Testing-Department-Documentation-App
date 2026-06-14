using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Queries
{
    public class GetManufacturingAttachmentForDownloadQuery : IRequest<ManufacturingAttachmentDownloadVm>
    {
        public int Id { get; set; }
    }

    public class ManufacturingAttachmentDownloadVm
    {
        public required string FileName { get; set; }
        public required string BlobUri { get; set; }
    }
}
