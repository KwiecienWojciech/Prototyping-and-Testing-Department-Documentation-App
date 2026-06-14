// Application/Features/Prototypes/ComponentQualityLinks/Commands/Delete/DeleteComponentQualityLinkCommand.cs
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ComponentQualityLinks.Commands.Delete
{
    public class DeleteComponentQualityLinkCommand : IRequest<Unit>
    {
        public int Id { get; set; }  // zgodnie z encją
    }
}
