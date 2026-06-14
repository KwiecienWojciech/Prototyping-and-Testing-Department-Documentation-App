using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Commands.UploadFmeaAttachment
{
    public class UploadFmeaAttachmentCommand : IRequest<FmeaAttachmentDto>
    {
        public int FmeaId { get; set; }
        public IFormFile File { get; set; } = null!;
        public string Description { get; set; } = string.Empty;

    }
}
