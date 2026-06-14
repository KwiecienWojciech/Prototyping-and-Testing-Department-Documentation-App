using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Commands.AddPrototypeOrder
{
    public class AddPrototypeCommand : IRequest<int>
    {
        public AddPrototypeOrderDto Dto { get; set; }
        public AddPrototypeCommand(AddPrototypeOrderDto dto)
        {
            Dto = dto;
        }
    }
}
