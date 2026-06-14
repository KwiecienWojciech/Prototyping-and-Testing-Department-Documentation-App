using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.TestingCenterAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.TestingCenterAttachments.Commands.Upload
{
    public class UploadTestingCenterAttachmentCommand : IRequest<TestingCenterAttachmentDto>
    {
        public int PrototypeOrderId { get; set; }
        public IFormFile File { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
    }
}
