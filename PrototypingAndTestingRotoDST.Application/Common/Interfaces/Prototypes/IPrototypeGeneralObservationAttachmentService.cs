using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservationAttachments.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes
{
    public interface IPrototypeGeneralObservationAttachmentService
    {
        Task<PrototypeGeneralObservationAttachmentDto> UploadAsync(
            IFormFile file,
            int generalObservationId,
            string description,
            CancellationToken cancellationToken);

        Task DeleteAsync(int prototypeGeneralObservationAttachmentId, CancellationToken cancellationToken);
    }

}
