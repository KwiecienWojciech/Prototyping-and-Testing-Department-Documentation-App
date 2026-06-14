using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Queries.Get
{
    public class GetBomQueryHandler : IRequestHandler<GetBomQuery, BomAttachmentDto?>
    {
        private readonly IPrototypeBomService _service;
        public GetBomQueryHandler(IPrototypeBomService service) => _service = service;

        public async Task<BomAttachmentDto?> Handle(GetBomQuery request, CancellationToken ct)
        {
            var e = await _service.GetAsync(request.PrototypeOrderId, ct);
            if (e == null) return null;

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
