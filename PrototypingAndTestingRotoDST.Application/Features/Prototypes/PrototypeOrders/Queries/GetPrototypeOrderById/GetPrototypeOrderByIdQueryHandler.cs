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
using PrototypingAndTestingRotoDST.Application.Features.TestOrders.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Queries.GetPrototypeOrderById
{
    public class GetPrototypeOrderByIdQueryHandler : IRequestHandler<GetPrototypeOrderByIdQuery, PrototypeOrderDetailsDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetPrototypeOrderByIdQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PrototypeOrderDetailsDto> Handle(GetPrototypeOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _context.PrototypeOrders
                .Include(po => po.PrototypeRevisions)
                .Include(po => po.ManufacturingAttachments)
                .Include(po => po.ProcessQualityAttachments)
                .Include(po => po.ProductQualityAttachments)
                .Include(po => po.TestingCenterAttachments)
                .Include(po => po.BomAttachment)
                .Include(po => po.TestOrders)
                .Include(po => po.Photos)
                .Include(po => po.ComponentQualityLinks)
                .Include(po => po.GeneralObservations)         
                    .ThenInclude(o => o.Attachments)
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            return _mapper.Map<PrototypeOrderDetailsDto>(entity);
        }
    }

}
