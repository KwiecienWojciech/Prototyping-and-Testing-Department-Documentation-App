using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Observations.Commands
{
    public class CreateObservationCommand : IRequest<ObservationDto>
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int TestOrderId { get; set; }
    }
}
