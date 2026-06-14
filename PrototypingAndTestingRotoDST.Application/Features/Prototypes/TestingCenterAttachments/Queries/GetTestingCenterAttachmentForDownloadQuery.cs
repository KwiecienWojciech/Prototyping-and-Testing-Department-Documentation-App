using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.TestingCenterAttachments.Queries
{
    public class GetTestingCenterAttachmentForDownloadQuery : IRequest<TestingCenterAttachmentDownloadVm>
    {
        public int Id { get; set; }
    }

    public class TestingCenterAttachmentDownloadVm
    {
        public required string FileName { get; set; }
        public required string BlobUri { get; set; }
    }
}
