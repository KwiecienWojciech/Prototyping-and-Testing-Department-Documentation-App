using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.ValidationAssignment.Commands
{
    public class UnassignValidationFromPrototypeCommandValidator : AbstractValidator<UnassignValidationFromPrototypeCommand>
    {
        public UnassignValidationFromPrototypeCommandValidator()
        {
            RuleFor(x => x.PrototypeOrderId).GreaterThan(0);
            RuleFor(x => x.TestOrderId).GreaterThan(0);
        }
    }
}
