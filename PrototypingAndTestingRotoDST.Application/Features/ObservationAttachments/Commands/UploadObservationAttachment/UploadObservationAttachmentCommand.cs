using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Commands.UploadObservationAttachment
{
    public class UploadObservationAttachmentCommand : IRequest<ObservationAttachmentDto>
    {
        public int ObservationId { get; set; }
        public IFormFile File { get; set; } = null!;
        public string Description { get; set; } = string.Empty;

    }
}
