using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypePhotos.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypePhotos.Commands.Upload
{
    public class UploadPrototypePhotosHandler
    : IRequestHandler<UploadPrototypePhotosCommand, IReadOnlyList<PrototypePhotoDto>>
    {
        private readonly IPrototypePhotoService _service;
        private readonly ILogger<UploadPrototypePhotosHandler> _logger;

        public UploadPrototypePhotosHandler(IPrototypePhotoService service, ILogger<UploadPrototypePhotosHandler> logger)
        {
            _service = service;
            _logger = logger;
        }

        public async Task<IReadOnlyList<PrototypePhotoDto>> Handle(UploadPrototypePhotosCommand request, CancellationToken ct)
        {
            _logger.LogInformation("Handler called: PrototypeOrderId={Id}, Files={Count}",
                request.PrototypeOrderId, request.Files?.Count ?? 0);

            var result = await _service.UploadAsync(request.PrototypeOrderId, request.Files, ct);

            _logger.LogInformation("Handler finished: Uploaded={Count}", result?.Count ?? 0);
            return result;
        }
    }
}
