using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes
{
    public interface IPrototypeManufacturingAttachmentsService
    {
        Task<ManufacturingAttachment> CreateAndUploadAsync(IFormFile file, int prototypeOrderId, string description, string uploadedBy, CancellationToken cancellationToken);
        Task DeleteAttachmentAsync(int manufacturingAttachmentId, string deletedBy, CancellationToken cancellationToken);
    }
}
