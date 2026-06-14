using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes
{
    public interface IPrototypeProcessQualityAttachmentsService
    {
        Task<ProcessQualityAttachment> CreateAndUploadAsync(IFormFile file, int prototypeOrderId, string description, string uploadedBy, CancellationToken cancellationToken);
        Task DeleteAttachmentAsync(int processQualityAttachmentId, string deletedBy, CancellationToken cancellationToken);
    }
}
