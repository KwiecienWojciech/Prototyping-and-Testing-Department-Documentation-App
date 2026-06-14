using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Utils;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Commands.Upload;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Commands.Upload
{
    public class UploadProductQualityAttachmentCommandHandler : IRequestHandler<UploadProductQualityAttachmentCommand, ProductQualityAttachmentDto>
    {
        private readonly IPrototypeProductQualityAttachmentsService _productQualityAttachmentService;
        private readonly ICurrentUserService _currentUser;

        public UploadProductQualityAttachmentCommandHandler(
            IPrototypeProductQualityAttachmentsService productQualityAttachmentService,
            ICurrentUserService currentUser)
        {
            _productQualityAttachmentService = productQualityAttachmentService;
            _currentUser = currentUser;
        }

        public async Task<ProductQualityAttachmentDto> Handle(UploadProductQualityAttachmentCommand request, CancellationToken cancellationToken)
        {
            // 1) Get email from user context and humanize to "First Last"
            var email = _currentUser.Email;
            var uploadedBy = HumanizeName.FromEmail(email);

            // 2) Create and upload
            var productQualityAttachment = await _productQualityAttachmentService.CreateAndUploadAsync(
                request.File,
                request.PrototypeOrderId,
                request.Description,
                uploadedBy,
                cancellationToken);

            // 3) Map to DTO
            return new ProductQualityAttachmentDto
            {
                Id = productQualityAttachment.Id,
                FileName = productQualityAttachment.FileName,
                BlobUri = productQualityAttachment.BlobUri,
                Description = productQualityAttachment.Description,
                UploadedAt = productQualityAttachment.UploadedAt,
                UploadedBy = productQualityAttachment.UploadedBy
            };
        }
    }
}
