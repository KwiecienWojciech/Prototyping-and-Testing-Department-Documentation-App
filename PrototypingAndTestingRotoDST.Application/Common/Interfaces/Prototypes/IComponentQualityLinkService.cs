using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ComponentQualityLinks.Commands.Create;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes
{
    public interface IComponentQualityLinkService
    {
        Task<ComponentQualityLink> CreateAsync(ComponentQualityLink entity, CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct);
    }
}
