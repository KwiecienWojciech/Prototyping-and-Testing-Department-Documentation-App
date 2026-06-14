using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

namespace PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Commands.CreateBox
{
    public class CreateBoxCommandHandler : IRequestHandler<CreateBoxCommand, int>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public CreateBoxCommandHandler(
            IApplicationDbContext context,
            IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<int> Handle(CreateBoxCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Dto;
            var entity = _mapper.Map<Domain.Entities.Warehouse.Box>(dto);
            _context.Boxes.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return entity.Id;
        }
    }
}
