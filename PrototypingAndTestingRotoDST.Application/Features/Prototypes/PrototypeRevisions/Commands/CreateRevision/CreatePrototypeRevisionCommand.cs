using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Commands.CreateRevision
{
    public class CreatePrototypeRevisionCommand : IRequest<PrototypeRevisionDto>
    {
        public int PrototypeOrderId { get; set; }   
        public string? Name { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
