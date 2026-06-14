using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Commands.Update
{
    public class UpdateGeneralObservationCommand : IRequest<GeneralObservationDto>
    {
        public UpdateGeneralObservationDto Dto { get; set; }
    }
}
