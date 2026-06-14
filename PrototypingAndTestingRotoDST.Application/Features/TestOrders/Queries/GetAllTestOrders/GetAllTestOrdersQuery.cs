using MediatR;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;

namespace PrototypingAndTestingRotoDST.Application.TestOrders.Queries.GetAllTestOrders
{
    public class GetAllTestOrdersQuery : IRequest<List<TestOrderDto>>
    {
    }
}
