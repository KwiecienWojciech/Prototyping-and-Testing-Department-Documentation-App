using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;
using AutoMapper;

namespace PrototypingAndTestingRotoDST.Application.TestOrders.Queries.GetAllTestOrders
{
    public class GetAllTestOrdersQueryHandler : IRequestHandler<GetAllTestOrdersQuery, List<TestOrderDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetAllTestOrdersQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<TestOrderDto>> Handle(GetAllTestOrdersQuery request, CancellationToken cancellationToken)
        {
            var testOrders = await _context.TestOrders
                .Include(x => x.Project)
                .Include(x => x.TestOrderOwners) // <--- dodane
                    .ThenInclude(x => x.Owner)   // <--- dodane
                .ToListAsync(cancellationToken);


            return _mapper.Map<List<TestOrderDto>>(testOrders);
        }
    }
}
