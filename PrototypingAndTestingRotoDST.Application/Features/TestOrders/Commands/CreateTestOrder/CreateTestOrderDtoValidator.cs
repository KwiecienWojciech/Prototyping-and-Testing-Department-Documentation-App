using FluentValidation;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;

public class CreateTestOrderDtoValidator : AbstractValidator<CreateTestOrderDto>
{
    public CreateTestOrderDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Validation Order Name is required.");

        RuleFor(x => x.ProjectId)
            .NotEmpty().WithMessage("Project is required.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.");

        RuleFor(x => x.EstimatedEndDate)
            .NotEmpty().WithMessage("Estimated end date is required.");
    }
}
