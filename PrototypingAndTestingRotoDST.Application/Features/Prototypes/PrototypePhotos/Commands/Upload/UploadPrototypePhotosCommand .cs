using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypePhotos.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypePhotos.Commands.Upload
{
    public class UploadPrototypePhotosCommand : IRequest<IReadOnlyList<PrototypePhotoDto>>
    {
        public int PrototypeOrderId { get; set; }
        public IReadOnlyList<IFormFile> Files { get; set; } = Array.Empty<IFormFile>();
    }
}
