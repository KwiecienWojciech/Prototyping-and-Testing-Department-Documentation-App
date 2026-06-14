using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Items.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Warehouse.Items.Commands.CreateItem
{
    public class CreateItemCommand : IRequest<int>
    {
        public CreateItemDto Dto { get; set; }
        public CreateItemCommand(CreateItemDto dto)
        {
            Dto = dto;
        }
    }
}
