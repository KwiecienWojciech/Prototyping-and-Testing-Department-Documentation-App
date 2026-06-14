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
    public class GetValidationDetailsQueryHandler
        : IRequestHandler<GetValidationDetailsQuery, TestOrderForPrototypeDetailsDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetValidationDetailsQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<TestOrderForPrototypeDetailsDto> Handle(GetValidationDetailsQuery request, CancellationToken ct)
        {
            // Project to DTO to avoid materializing full entities
            var dto = await _context.TestOrders
                .AsNoTracking()
                .Where(t => t.Id == request.TestOrderId)
                .Include(t => t.Project) // ensure project is available for mapping
                .ProjectTo<TestOrderForPrototypeDetailsDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(ct);

            if (dto == null)
                throw new KeyNotFoundException($"TestOrder {request.TestOrderId} not found.");

            return dto;
        }
    }
}
