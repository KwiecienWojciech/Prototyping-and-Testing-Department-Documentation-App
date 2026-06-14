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
    public class GetAssignedValidationsQueryHandler
        : IRequestHandler<GetAssignedValidationsQuery, List<TestOrderAssignedDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetAssignedValidationsQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<TestOrderAssignedDto>> Handle(GetAssignedValidationsQuery request, CancellationToken ct)
        {
            // Return TestOrders that are assigned to the given PrototypeOrder
            return await _context.TestOrders
                .AsNoTracking()
                .Where(t => t.PrototypeOrderId == request.PrototypeOrderId)
                .OrderBy(t => t.Name)
                .ProjectTo<TestOrderAssignedDto>(_mapper.ConfigurationProvider)
                .ToListAsync(ct);
        }
    }
}
