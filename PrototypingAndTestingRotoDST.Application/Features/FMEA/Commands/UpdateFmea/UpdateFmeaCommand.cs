using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.FMEA.Commands.UpdateFmea
{
    public class UpdateFmeaCommand : IRequest<FmeaDto>
    {
        public UpdateFmeaDto Dto { get; set; }
    }
}
