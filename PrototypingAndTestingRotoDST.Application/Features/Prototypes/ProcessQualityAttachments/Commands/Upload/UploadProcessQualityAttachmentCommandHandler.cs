using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Utils;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Commands.Upload;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Commands.Upload
{
    public class UploadProcessQualityAttachmentCommandHandler : IRequestHandler<UploadProcessQualityAttachmentCommand, ProcessQualityAttachmentDto>
    {
        private readonly IPrototypeProcessQualityAttachmentsService _processQualityAttachmentService;
        private readonly ICurrentUserService _currentUser;

        public UploadProcessQualityAttachmentCommandHandler(
            IPrototypeProcessQualityAttachmentsService processQualityAttachmentService,
            ICurrentUserService currentUser)
        {
            _processQualityAttachmentService = processQualityAttachmentService;
            _currentUser = currentUser;
        }

        public async Task<ProcessQualityAttachmentDto> Handle(UploadProcessQualityAttachmentCommand request, CancellationToken cancellationToken)
        {
            // 1) Get email from user context and humanize to "First Last"
            var email = _currentUser.Email;
            var uploadedBy = HumanizeName.FromEmail(email);

            // 2) Create and upload
            var processQualityAttachment = await _processQualityAttachmentService.CreateAndUploadAsync(
                request.File,
                request.PrototypeOrderId,
                request.Description,
                uploadedBy,
                cancellationToken);

            // 3) Map to DTO
            return new ProcessQualityAttachmentDto
            {
                Id = processQualityAttachment.Id,
                FileName = processQualityAttachment.FileName,
                BlobUri = processQualityAttachment.BlobUri,
                Description = processQualityAttachment.Description,
                UploadedAt = processQualityAttachment.UploadedAt,
                UploadedBy = processQualityAttachment.UploadedBy
            };
        }
    }
}
