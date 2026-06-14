using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypePhotos.Commands.Delete
{
    public class DeletePrototypePhotoHandler : IRequestHandler<DeletePrototypePhotoCommand, Unit>
    {
        private readonly IPrototypePhotoService _service;
        public DeletePrototypePhotoHandler(IPrototypePhotoService service) => _service = service;

        public async Task<Unit> Handle(DeletePrototypePhotoCommand request, CancellationToken ct)
        {
            await _service.DeleteAsync(request.PhotoId, ct);
            return Unit.Value;
        }
    }
}
