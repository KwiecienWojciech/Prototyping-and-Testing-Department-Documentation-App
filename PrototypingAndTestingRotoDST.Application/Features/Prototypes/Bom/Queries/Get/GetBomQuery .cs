using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.Bom.Queries.Get
{
    public class GetBomQuery : IRequest<BomAttachmentDto?>
    {
        public int PrototypeOrderId { get; set; }
    }
}
