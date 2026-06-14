using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Observations.Commands.UpdateObservation
{
    public class UpdateObservationCommand : IRequest<ObservationDto>
    {
        public UpdateObservationDto Dto { get; set; } 
    }
}
