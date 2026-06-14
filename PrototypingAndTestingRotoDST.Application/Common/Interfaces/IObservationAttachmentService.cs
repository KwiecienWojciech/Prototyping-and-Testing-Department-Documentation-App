using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces
{
    public interface IObservationAttachmentService
    {
        Task<ObservationAttachmentDto> UploadAsync(IFormFile file, int observationId, string description, CancellationToken cancellationToken);
        Task DeleteAsync(int observationAttachmentId, CancellationToken cancellationToken);
    }
}
