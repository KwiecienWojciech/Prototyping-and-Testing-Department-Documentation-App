using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Queries.GetAllPrototypeOrders
{
    public class GetAllPrototypeOrdersQuery : IRequest<List<PrototypeOrderDto>>
    {
    }
}
