using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Commands.Upload
{
    public class UploadBomCommand : IRequest<BomAttachmentDto>
    {
        public int PrototypeOrderId { get; set; }
        public IFormFile File { get; set; } = null!;
    }
}
