using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Commands.Delete
{
    public record DeleteGeneralObservationCommand(int Id, int PrototypeOrderId) : IRequest<Unit>;
}
