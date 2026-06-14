using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.FmeaLinks.Dtos;
using PrototypingAndTestingRotoDST.Application.Observations.Commands;

namespace PrototypingAndTestingRotoDST.Application.Features.FmeaLinks.Commands.CreateFmeaLink
{
    public class CreateFmeaLinkCommandHandler : IRequestHandler<CreateFmeaLinkCommand, FmeaLinkDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly IFmeaLinkService _fmeaLinkService;
        private readonly IMapper _mapper;

        public CreateFmeaLinkCommandHandler(
            IApplicationDbContext context,
            IFmeaLinkService fmeaLinkService,
            IMapper mapper)
        {
            _context = context;
            _fmeaLinkService = fmeaLinkService;
            _mapper = mapper;
        }

        public async Task<FmeaLinkDto> Handle(CreateFmeaLinkCommand request, CancellationToken cancellationToken)
        {
            var entity = _fmeaLinkService.Add(request.FmeaId, request.Url, request.Description);

            _context.testOrderFmeaLinks.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<FmeaLinkDto>(entity);
        }
    }
}
