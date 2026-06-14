using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Commands.DeleteRevision
{
    public class DeletePrototypeRevisionCommand : IRequest<Unit>
    {
        public int Id { get; set; }
    }
    
}
