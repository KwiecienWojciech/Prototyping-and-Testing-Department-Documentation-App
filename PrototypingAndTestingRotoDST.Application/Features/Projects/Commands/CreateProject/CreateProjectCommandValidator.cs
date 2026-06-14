using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

namespace PrototypingAndTestingRotoDST.Application.Projects.Commands.CreateProject
{
    public class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
    {
        public CreateProjectCommandValidator(IApplicationDbContext context)
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Project name is required.")
                .MaximumLength(100).WithMessage("Project name must not exceed 100 characters.")
                .WithMessage("Project name must be unique.");
        }
    }
}
