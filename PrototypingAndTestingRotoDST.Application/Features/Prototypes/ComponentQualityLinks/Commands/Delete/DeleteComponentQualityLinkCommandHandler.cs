// Application/Features/Prototypes/ComponentQualityLinks/Commands/Delete/DeleteComponentQualityLinkCommandHandler.cs
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ComponentQualityLinks.Commands.Delete
{
    public class DeleteComponentQualityLinkCommandHandler : IRequestHandler<DeleteComponentQualityLinkCommand, Unit>
    {
        private readonly IComponentQualityLinkService _service;

        public DeleteComponentQualityLinkCommandHandler(IComponentQualityLinkService service)
        {
            _service = service;
        }

        public async Task<Unit> Handle(DeleteComponentQualityLinkCommand request, CancellationToken cancellationToken)
        {
            if (request.Id <= 0)
                throw new ArgumentException("Invalid link ID.");

            await _service.DeleteAsync(request.Id, cancellationToken);
            return Unit.Value;
        }
    }
}
