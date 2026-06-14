using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Queries
{
    public class GetProcessQualityAttachmentForDownloadQuery : IRequest<ProcessQualityAttachmentDownloadVm>
    {
        public int Id { get; set; }
    }

    public class ProcessQualityAttachmentDownloadVm
    {
        public required string FileName { get; set; }
        public required string BlobUri { get; set; }
    }
}
