using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Exceptions;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Commands.UpdateObservation;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;

namespace PrototypingAndTestingRotoDST.Application.Features.FMEA.Commands.UpdateFmea
{
    public class UpdateFmeaCommandHandler : IRequestHandler<UpdateFmeaCommand, FmeaDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly IFmeaService _fmeaService;
        private readonly IMapper _mapper;

        public UpdateFmeaCommandHandler(
            IApplicationDbContext context,
            IFmeaService fmeaService,
            IMapper mapper)
        {
            _context = context;
            _fmeaService = fmeaService;
            _mapper = mapper;
        }

        public async Task<FmeaDto> Handle(UpdateFmeaCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Dto;

            var fmea = await _context.fmeas
                .FirstOrDefaultAsync(o => o.Id == dto.Id, cancellationToken);

            if (fmea == null)
                throw new NotFoundException(nameof(Fmea), dto.Id);

            _fmeaService.UpdateFmea(fmea, dto);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<FmeaDto>(fmea);
        }
    }
}
