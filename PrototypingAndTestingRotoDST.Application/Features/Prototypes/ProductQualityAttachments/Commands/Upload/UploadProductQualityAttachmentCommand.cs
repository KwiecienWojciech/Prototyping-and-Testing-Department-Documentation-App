using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Commands.Upload
{
    public class UploadProductQualityAttachmentCommand : IRequest<ProductQualityAttachmentDto>
    {
        public int PrototypeOrderId { get; set; }
        public IFormFile File { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
    }
}
