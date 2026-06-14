using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Dtos;


namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces
{
    public interface IFmeaAttachmentService
    {
        Task<FmeaAttachmentDto> UploadAsync(IFormFile file, int fmeaId, string description, CancellationToken cancellationToken);
        Task DeleteAsync(int fmeaAttachmentId, CancellationToken cancellationToken);
    }
}
