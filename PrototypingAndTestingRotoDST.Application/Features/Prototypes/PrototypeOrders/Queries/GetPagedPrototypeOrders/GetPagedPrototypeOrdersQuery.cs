using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Models;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Queries.GetPagedPrototypeOrders
{
    public class GetPagedPrototypeOrdersQuery : IRequest<PagedResult<PrototypeOrderDto>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;

        // Optional server-side filter (ProductId contains)
        public string? ProductIdFilter { get; init; }
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; }
    }
}