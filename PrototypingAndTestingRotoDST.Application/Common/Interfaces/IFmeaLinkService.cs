using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.FmeaLinks.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces
{
    public interface IFmeaLinkService
    {
        TestOrderFmeaLink Add(int fmeaId, string url, string description);
        Task RemoveAsync(int fmeaLinkId, CancellationToken cancellationToken = default);
    }
}
