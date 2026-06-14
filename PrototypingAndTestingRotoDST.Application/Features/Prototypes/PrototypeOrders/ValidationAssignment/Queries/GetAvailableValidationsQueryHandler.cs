using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.ValidationAssignment.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.ValidationAssignment.Queries
{
    public class GetAvailableValidationsQueryHandler
        : IRequestHandler<GetAvailableValidationsQuery, List<TestOrderLookupDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetAvailableValidationsQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<TestOrderLookupDto>> Handle(GetAvailableValidationsQuery request, CancellationToken cancellationToken)
        {
            // Get TestOrders that are not assigned to any PrototypeOrder
            return await _context.TestOrders
                .AsNoTracking()
                .Where(t => t.PrototypeOrderId == null)
                .OrderBy(t => t.Name)
                .ProjectTo<TestOrderLookupDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}
