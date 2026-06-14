using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.TestOrders.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Queries.GetPrototypeOrderById
{
    public record GetPrototypeOrderByIdQuery(int Id) : IRequest<PrototypeOrderDetailsDto>;
}
