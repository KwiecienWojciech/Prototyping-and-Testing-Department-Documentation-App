using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Utils;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Commands.Upload;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.TestingCenterAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.TestingCenterAttachments.Commands.Upload
{
    public class UploadTestingCenterAttachmentCommandHandler : IRequestHandler<UploadTestingCenterAttachmentCommand, TestingCenterAttachmentDto>
    {
        private readonly IPrototypeTestingCenterAttachmentsService _testingCenterAttachmentService;
        private readonly ICurrentUserService _currentUser;

        public UploadTestingCenterAttachmentCommandHandler(
            IPrototypeTestingCenterAttachmentsService testingCenterAttachmentService,
            ICurrentUserService currentUser)
        {
            _testingCenterAttachmentService = testingCenterAttachmentService;
            _currentUser = currentUser;
        }

        public async Task<TestingCenterAttachmentDto> Handle(UploadTestingCenterAttachmentCommand request, CancellationToken cancellationToken)
        {
            // 1) Get email from user context and humanize to "First Last"
            var email = _currentUser.Email;
            var uploadedBy = HumanizeName.FromEmail(email);

            // 2) Create and upload
            var testingCenterAttachment = await _testingCenterAttachmentService.CreateAndUploadAsync(
                request.File,
                request.PrototypeOrderId,
                request.Description,
                uploadedBy,
                cancellationToken);

            // 3) Map to DTO
            return new TestingCenterAttachmentDto
            {
                Id = testingCenterAttachment.Id,
                FileName = testingCenterAttachment.FileName,
                BlobUri = testingCenterAttachment.BlobUri,
                Description = testingCenterAttachment.Description,
                UploadedAt = testingCenterAttachment.UploadedAt,
                UploadedBy = testingCenterAttachment.UploadedBy
            };
        }
    }
}
