using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Observations.Commands.DeleteObservation
{
    public class DeleteObservationCommand: IRequest<Unit>
    {
        public int ObservationId { get; set; }
    }
}
