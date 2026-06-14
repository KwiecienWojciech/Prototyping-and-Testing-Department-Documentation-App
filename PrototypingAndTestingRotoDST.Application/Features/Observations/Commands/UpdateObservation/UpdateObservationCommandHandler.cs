// Application/Features/Observations/Commands/UpdateObservation/UpdateObservationCommandHandler.cs
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Exceptions;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Application.Features.Observations.Commands.UpdateObservation
{
    public class UpdateObservationCommandHandler : IRequestHandler<UpdateObservationCommand, ObservationDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly IObservationService _observationService;
        private readonly IMapper _mapper;

        public UpdateObservationCommandHandler(
            IApplicationDbContext context,
            IObservationService observationService,
            IMapper mapper)
        {
            _context = context;
            _observationService = observationService;
            _mapper = mapper;
        }

        public async Task<ObservationDto> Handle(UpdateObservationCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Dto;

            var observation = await _context.Observations
                .FirstOrDefaultAsync(o => o.Id == dto.Id, cancellationToken);

            if (observation == null)
                throw new NotFoundException(nameof(Observation), dto.Id);

            _observationService.UpdateObservation(observation, dto);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<ObservationDto>(observation);
        }
    }
}
