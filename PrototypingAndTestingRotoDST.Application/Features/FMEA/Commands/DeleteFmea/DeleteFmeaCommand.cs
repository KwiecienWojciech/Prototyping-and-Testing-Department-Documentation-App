using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.FMEA.Commands.DeleteFmea
{
    public class DeleteFmeaCommand : IRequest<Unit>
    {
        public int FmeaId { get; set; }
    }
}
