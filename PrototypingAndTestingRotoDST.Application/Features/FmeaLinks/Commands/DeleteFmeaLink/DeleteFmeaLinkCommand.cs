using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.FmeaLinks.Commands.DeleteFmeaLink
{
    public class DeleteFmeaLinkCommand : IRequest<Unit>
    {
        public int FmeaLinkId { get; set; }
    }
}
