using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Items.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Warehouse.Items.Queries.GetAllItems
{
    public class GetAllItemsQuery : IRequest<List<ItemDto>>
    {
    }
}
