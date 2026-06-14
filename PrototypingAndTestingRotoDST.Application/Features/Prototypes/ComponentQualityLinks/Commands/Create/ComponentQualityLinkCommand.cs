using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ComponentQualityLinks.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.ComponentQualityLinks.Commands.Create
{
    public class ComponentQualityLinkCommand : IRequest<ComponentQualityLinkDto>
    {
        public string Description { get; set; }
        public string Url { get; set; }
        public int PrototypeOrderId { get; set; }
    }
}
