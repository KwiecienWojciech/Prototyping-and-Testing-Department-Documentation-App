using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Common.Utils;
using PrototypingAndTestingRotoDST.Application.Features.Attachments.Commands.UploadAttachment;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Commands.Upload
{
    public class UploadManufacturingAttachmentCommandHandler : IRequestHandler<UploadManufacturingAttachmentCommand, ManufacturingAttachmentDto>
    {
        private readonly IPrototypeManufacturingAttachmentsService _manufacturingAttachmentService;
        private readonly ICurrentUserService _currentUser;

        public UploadManufacturingAttachmentCommandHandler(
            IPrototypeManufacturingAttachmentsService manufacturingAttachmentService,
            ICurrentUserService currentUser)
        {
            _manufacturingAttachmentService = manufacturingAttachmentService;
            _currentUser = currentUser;
        }

        public async Task<ManufacturingAttachmentDto> Handle(UploadManufacturingAttachmentCommand request, CancellationToken cancellationToken)
        {
            // 1) Get email from user context and humanize to "First Last"
            var email = _currentUser.Email;
            var uploadedBy = HumanizeName.FromEmail(email);

            // 2) Create and upload
            var manufacturingAttachment = await _manufacturingAttachmentService.CreateAndUploadAsync(
                request.File,
                request.PrototypeOrderId,
                request.Description,
                uploadedBy,
                cancellationToken);

            // 3) Map to DTO
            return new ManufacturingAttachmentDto
            {
                Id = manufacturingAttachment.Id,
                FileName = manufacturingAttachment.FileName,
                BlobUri = manufacturingAttachment.BlobUri,
                Description = manufacturingAttachment.Description,
                UploadedAt = manufacturingAttachment.UploadedAt,
                UploadedBy = manufacturingAttachment.UploadedBy
            };
        }
    }
}
