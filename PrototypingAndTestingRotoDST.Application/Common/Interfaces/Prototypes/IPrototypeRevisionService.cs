using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Commands.CreateRevision;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Commands.Create;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes
{
    public interface IPrototypeRevisionService
    {
        Task<PrototypeRevisionDto> CreateRevisionAsync(CreatePrototypeRevisionCommand request, CancellationToken cancellationToken);
        Task DeleteRevisionAsync(int revisionId, CancellationToken cancellationToken);
    }
}
