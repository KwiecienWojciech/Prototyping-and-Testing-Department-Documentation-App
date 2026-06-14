using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Exceptions;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Commands.UpdateObservation;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Commands.Update
{
    public class UpdateGeneralObservationCommandHandler : IRequestHandler<UpdateGeneralObservationCommand, GeneralObservationDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly IPrototypeGeneralObservationService _prototypeGeneralObservationService;
        private readonly IMapper _mapper;

        public UpdateGeneralObservationCommandHandler(
            IApplicationDbContext context,
            IPrototypeGeneralObservationService prototypeGeneralObservationService,
            IMapper mapper)
        {
            _context = context;
            _prototypeGeneralObservationService = prototypeGeneralObservationService;
            _mapper = mapper;
        }
        public async Task<GeneralObservationDto> Handle(UpdateGeneralObservationCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Dto;

            var generalObservation = await _context.PrototypeGeneralObservations
                .FirstOrDefaultAsync(o => o.Id == dto.Id, cancellationToken);

            if (generalObservation == null)
                throw new NotFoundException(nameof(PrototypeGeneralObservation), dto.Id);

            _prototypeGeneralObservationService.UpdateGeneralObservation(generalObservation, dto);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<GeneralObservationDto>(generalObservation);
        }
    }
}
