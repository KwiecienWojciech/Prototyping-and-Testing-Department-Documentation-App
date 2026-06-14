using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using AutoMapper;

namespace PrototypingAndTestingRotoDST.Application.Observations.Commands
{
    public class CreateObservationCommandHandler : IRequestHandler<CreateObservationCommand, ObservationDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly IObservationService _observationService;
        private readonly IMapper _mapper;

        public CreateObservationCommandHandler(
            IApplicationDbContext context,
            IObservationService observationService,
            IMapper mapper)
        {
            _context = context;
            _observationService = observationService;
            _mapper = mapper;
        }

        public async Task<ObservationDto> Handle(CreateObservationCommand request, CancellationToken cancellationToken)
        {
            var entity = _observationService.CreateObservation(request);

            _context.Observations.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<ObservationDto>(entity);
        }
    }
}
