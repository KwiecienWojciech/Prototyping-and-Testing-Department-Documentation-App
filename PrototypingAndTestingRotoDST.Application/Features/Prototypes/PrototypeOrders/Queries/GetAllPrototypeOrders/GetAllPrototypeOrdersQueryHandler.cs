using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;
using PrototypingAndTestingRotoDST.Application.TestOrders.Queries.GetAllTestOrders;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Queries.GetAllPrototypeOrders
{
    public class GetAllPrototypeOrdersQueryHandler : IRequestHandler<GetAllPrototypeOrdersQuery, List<PrototypeOrderDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetAllPrototypeOrdersQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<PrototypeOrderDto>> Handle(GetAllPrototypeOrdersQuery request, CancellationToken cancellationToken)
        {
            var prototypeOrders = await _context.PrototypeOrders
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<PrototypeOrderDto>>(prototypeOrders);
        }
    }
}
