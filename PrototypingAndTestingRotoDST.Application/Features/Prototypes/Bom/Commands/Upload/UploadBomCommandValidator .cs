using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Commands.Upload
{
    public class UploadBomCommandValidator : AbstractValidator<UploadBomCommand>
    {
        public UploadBomCommandValidator()
        {
            RuleFor(x => x.PrototypeOrderId).GreaterThan(0);
            RuleFor(x => x.File).NotNull().Must(f => f.Length > 0).WithMessage("File is empty.");
            // Optional: restrict to PDF
            // RuleFor(x => x.File.ContentType)
            //   .Must(ct => ct?.Contains("pdf", StringComparison.OrdinalIgnoreCase) == true)
            //   .WithMessage("Only PDF BOM is allowed.");
        }
    }
}
