using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Commands.Upload
{
    public class UploadManufacturingAttachmentCommandValidator : AbstractValidator<UploadManufacturingAttachmentCommand>
    {
        public UploadManufacturingAttachmentCommandValidator()
        {
            Transform(x => x.Description, s => s?.Trim());
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("An English description for the file is required")
                .MaximumLength(500).WithMessage("Description must be at most 500 characters.");

            RuleFor(x => x.File)
                .NotNull().WithMessage("File is required.");
        }
    }
}
