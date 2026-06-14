using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Commands.UploadObservationAttachment;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Commands.UploadFmeaAttachment
{
    public class FmeaAttachmentCommandHandler : IRequestHandler<UploadFmeaAttachmentCommand, FmeaAttachmentDto>
    {
        private readonly IFmeaAttachmentService _attachmentService;

        public FmeaAttachmentCommandHandler(IFmeaAttachmentService attachmentService)
        {
            _attachmentService = attachmentService;
        }

        public async Task<FmeaAttachmentDto> Handle(UploadFmeaAttachmentCommand request, CancellationToken cancellationToken)
        {
            return await _attachmentService.UploadAsync(request.File, request.FmeaId, request.Description, cancellationToken);
        }
    }
}
