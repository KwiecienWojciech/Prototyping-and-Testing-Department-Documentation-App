using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes.Enums;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Commands.AddPrototypeOrder
{
    public class AddPrototypeOrderValidator : AbstractValidator<AddPrototypeOrderDto>
    {
        public AddPrototypeOrderValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Prototype Name is required.");

            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("Product ID is required.");

            RuleFor(x => x.PrototypePurpose)
                .NotEmpty().WithMessage("Prototype Purpose is required.")
                .MaximumLength(500).WithMessage("Prototype Purpose must not exceed 500 characters.");

            RuleFor(x => x.PrototypeDescription)
                .NotEmpty().WithMessage("Prototype Description is required.")
                .MaximumLength(1000).WithMessage("Prototype Description must not exceed 1000 characters.");

            RuleFor(x => x.PrototypeType)
                .NotEmpty().WithMessage("Prototype Type is required.")
                .Must(type => Enum.TryParse(type, out PrototypeType _))
                .WithMessage("Invalid Prototype Type specified. Valid values are: Alpha, Beta, Gamma.");
        }
    }
}
