using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.ValidationAssignment.Commands
{
    public record AssignValidationToPrototypeCommand(int PrototypeOrderId, int TestOrderId, string? ActingUserEmail, bool IsAdmin)
        : IRequest<Unit>;
}
