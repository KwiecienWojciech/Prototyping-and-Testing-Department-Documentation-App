using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Commands.Upload
{
    public class UploadProcessQualityAttachmentCommand : IRequest<ProcessQualityAttachmentDto>
    {
        public int PrototypeOrderId { get; set; }
        public IFormFile File { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
    }
}
