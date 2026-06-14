using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.FMEA.Commands.CreateFmea
{
    public class CreateFmeaCommand : IRequest<FmeaDto>
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int TestOrderId { get; set; }
    }
}
