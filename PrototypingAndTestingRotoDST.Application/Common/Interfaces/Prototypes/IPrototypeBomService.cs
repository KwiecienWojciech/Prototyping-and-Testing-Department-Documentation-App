using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes
{
    public interface IPrototypeBomService
    {
        Task<BomAttachment> CreateAndUploadAsync(IFormFile file, int prototypeOrderId, string uploadedBy, CancellationToken ct);
        Task DeleteAsync(int prototypeOrderId, string deletedBy, CancellationToken ct);
        Task<BomAttachment?> GetAsync(int prototypeOrderId, CancellationToken ct);
    }
}
