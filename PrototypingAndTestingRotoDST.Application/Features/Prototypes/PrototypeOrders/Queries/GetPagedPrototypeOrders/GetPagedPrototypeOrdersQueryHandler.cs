using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Models;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Queries.GetPagedPrototypeOrders
{
    public class GetPagedPrototypeOrdersQueryHandler
        : IRequestHandler<GetPagedPrototypeOrdersQuery, PagedResult<PrototypeOrderDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetPagedPrototypeOrdersQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PagedResult<PrototypeOrderDto>> Handle(GetPagedPrototypeOrdersQuery request, CancellationToken ct)
        {
            var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
            var pageSize = request.PageSize < 1 ? 10 : request.PageSize;
            if (pageSize > 100) pageSize = 100;

            var query = _context.PrototypeOrders
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.ProductIdFilter))
            {
                var filter = request.ProductIdFilter.Trim();
                query = query.Where(x => x.ProductId != null && x.ProductId.Contains(filter));
            }

            query = request.SortBy switch
            {
                "ProductId" when request.SortDescending
                    => query.OrderByDescending(x => x.ProductId),

                "ProductId"
                    => query.OrderBy(x => x.ProductId),

                _ => query.OrderBy(x => x.Id)
            };

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<PrototypeOrderDto>(_mapper.ConfigurationProvider)
                .ToListAsync(ct);

            return new PagedResult<PrototypeOrderDto>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}