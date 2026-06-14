using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Commands.Create
{
    public class CreateGeneralObservationCommand : IRequest<GeneralObservationDto>
    {
        public string Name { get; set; } = string.Empty;
        public string? Observation { get; set; }
        public int PrototypeOrderId { get; set; }
    }
}
