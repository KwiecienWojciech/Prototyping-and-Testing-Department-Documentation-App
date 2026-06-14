using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypePhotos.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes
{
    public interface IPrototypePhotoService
    {
        // Upload multiple photos and return their DTOs
        Task<IReadOnlyList<PrototypePhotoDto>> UploadAsync(
        int prototypeOrderId,
        IEnumerable<IFormFile> files,     // <-- zmiana z IFormFileCollection
        CancellationToken ct);

        // List all photos for a given PrototypeOrder
        Task<IReadOnlyList<PrototypePhotoDto>> ListAsync(int prototypeOrderId, CancellationToken ct);

        // Delete by DB id
        Task DeleteAsync(int photoId, CancellationToken ct);
    }
}
