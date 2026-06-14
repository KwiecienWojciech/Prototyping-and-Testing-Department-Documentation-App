// Application/Features/Prototypes/PrototypeGeneralObservationAttachments/Commands/Upload/UploadPrototypeGeneralObservationAttachmentCommand.cs
using MediatR;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservationAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservationAttachments.Commands.Upload
{
    public class UploadPrototypeGeneralObservationAttachmentCommand : IRequest<PrototypeGeneralObservationAttachmentDto>
    {
        public IFormFile File { get; set; } = null!;
        public int GeneralObservationId { get; set; }
        public string? Description { get; set; }
    }
}
