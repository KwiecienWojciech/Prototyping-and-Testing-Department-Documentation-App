using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Observations.Commands;

namespace PrototypingAndTestingRotoDST.Application.Features.FMEA.Commands.CreateFmea
{
    public class CreateFmeaCommandHandler : IRequestHandler<CreateFmeaCommand, FmeaDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly IFmeaService _fmeaService;
        private readonly IMapper _mapper;

        public CreateFmeaCommandHandler(
            IApplicationDbContext context,
            IFmeaService fmeaService,
            IMapper mapper)
        {
            _context = context;
            _fmeaService = fmeaService;
            _mapper = mapper;
        }
        public async Task<FmeaDto> Handle(CreateFmeaCommand request, CancellationToken cancellationToken)
        {
            var entity = _fmeaService.CreateFmea(request);

            _context.fmeas.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<FmeaDto>(entity);
        }
    }
}
