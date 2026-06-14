using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Commands.CreateBox
{
    public class CreateBoxCommand : IRequest<int>
    {
        public CreateBoxDto Dto { get; set; }
        public CreateBoxCommand(CreateBoxDto dto)
        {
            Dto = dto;
        }
    }
}
