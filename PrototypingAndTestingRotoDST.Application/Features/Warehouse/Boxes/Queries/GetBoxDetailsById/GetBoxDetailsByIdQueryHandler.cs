using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Queries.GetBoxDetailsById
{
    public class GetBoxDetailsByIdQueryHandler : IRequestHandler<GetBoxDetailsByIdQuery, BoxDetailsDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetBoxDetailsByIdQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BoxDetailsDto> Handle(GetBoxDetailsByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _context.Boxes
                .Include(x => x.BoxItems)
                    .ThenInclude(bi => bi.Item)
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (entity == null)
            {
                return null; 
            }
            return _mapper.Map<BoxDetailsDto>(entity);

        }
    }
}
