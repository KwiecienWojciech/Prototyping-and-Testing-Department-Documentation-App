using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Commands.Upload
{
    public class UploadManufacturingAttachmentCommand : IRequest<ManufacturingAttachmentDto>
    {
        public int PrototypeOrderId { get; set; }
        public IFormFile File { get; set; } = null!;
        public string? Description { get; set; }
    }
}
