using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Commands.Create
{
    public class CreateGeneralObservationCommandHandler
    : IRequestHandler<CreateGeneralObservationCommand, GeneralObservationDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly IPrototypeGeneralObservationService _service;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUser; // <-- use existing service

        public CreateGeneralObservationCommandHandler(
            IApplicationDbContext context,
            IPrototypeGeneralObservationService service,
            IMapper mapper,
            ICurrentUserService currentUser)
        {
            _context = context;
            _service = service;
            _mapper = mapper;
            _currentUser = currentUser;
        }

        public async Task<GeneralObservationDto> Handle(CreateGeneralObservationCommand request, CancellationToken cancellationToken)
        {
            // Get email from your existing CurrentUserService
            var email = _currentUser.Email;

            // Create entity with derived creator fields
            var entity = _service.Create(request, email);

            _context.PrototypeGeneralObservations.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<GeneralObservationDto>(entity);
        }
    }
}
