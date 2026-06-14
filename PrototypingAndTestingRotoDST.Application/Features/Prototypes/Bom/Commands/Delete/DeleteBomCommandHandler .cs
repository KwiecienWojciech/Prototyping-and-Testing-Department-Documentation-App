using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Commands.Delete
{
    public class DeleteBomCommandHandler : IRequestHandler<DeleteBomCommand, Unit>
    {
        private readonly IPrototypeBomService _service;

        public DeleteBomCommandHandler(IPrototypeBomService service) => _service = service;

        public async Task<Unit> Handle(DeleteBomCommand request, CancellationToken ct)
        {
            await _service.DeleteAsync(request.PrototypeOrderId, request.DeletedBy ?? "Unknown", ct);
            return Unit.Value;
        }
    }
}
