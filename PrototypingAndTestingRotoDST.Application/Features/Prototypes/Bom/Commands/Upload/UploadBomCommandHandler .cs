using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Utils;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Dtos;
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Commands.Upload
{
    public class UploadBomCommandHandler : IRequestHandler<UploadBomCommand, BomAttachmentDto>
    {
        private readonly IPrototypeBomService _service;
        private readonly ICurrentUserService _currentUser;

        public UploadBomCommandHandler(IPrototypeBomService service, ICurrentUserService currentUser)
        {
            _service = service;
            _currentUser = currentUser;
        }

        public async Task<BomAttachmentDto> Handle(UploadBomCommand request, CancellationToken ct)
        {
            // Get display name from email
            var uploadedBy = HumanizeName.FromEmail(_currentUser.Email);

            var e = await _service.CreateAndUploadAsync(request.File, request.PrototypeOrderId, uploadedBy, ct);

            return new BomAttachmentDto
            {
                Id = e.Id,
                PrototypeOrderId = e.PrototypeOrderId,
                FileName = e.FileName,
                BlobUri = e.BlobUri,
                ContentType = e.ContentType,
                SizeBytes = e.SizeBytes,
                UploadedBy = e.UploadedBy,
                UploadedAt = e.UploadedAt
            };
        }
    }
}
