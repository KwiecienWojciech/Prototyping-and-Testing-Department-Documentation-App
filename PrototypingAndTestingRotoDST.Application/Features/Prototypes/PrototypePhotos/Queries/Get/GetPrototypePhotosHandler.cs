using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypePhotos.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypePhotos.Queries.Get
{
    public class GetPrototypePhotosHandler
        : IRequestHandler<GetPrototypePhotosQuery, IReadOnlyList<PrototypePhotoDto>>
    {
        private readonly IPrototypePhotoService _service;
        public GetPrototypePhotosHandler(IPrototypePhotoService service) => _service = service;

        public Task<IReadOnlyList<PrototypePhotoDto>> Handle(GetPrototypePhotosQuery request, CancellationToken ct)
            => _service.ListAsync(request.PrototypeOrderId, ct);
    }
}
