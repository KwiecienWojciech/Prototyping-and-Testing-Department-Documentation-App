using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Queries.Download
{
    public class GetBomForDownloadQuery : IRequest<BomDownloadVm?>
    {
        public int PrototypeOrderId { get; set; }
    }

    public class BomDownloadVm
    {
        public required string FileName { get; set; }
        public required string BlobUri { get; set; }
    }
}
