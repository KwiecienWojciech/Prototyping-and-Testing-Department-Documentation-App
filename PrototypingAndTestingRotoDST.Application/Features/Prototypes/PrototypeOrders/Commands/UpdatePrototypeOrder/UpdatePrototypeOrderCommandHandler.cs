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
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using static PrototypingAndTestingRotoDST.Application.Exceptions.NotFoundException;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Commands.UpdatePrototypeOrder
{
    public class UpdatePrototypeOrderCommandHandler : IRequestHandler<UpdatePrototypeOrderCommand, Unit>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IPrototypeOrdersService _prototypeOrderService;

        public UpdatePrototypeOrderCommandHandler(
            IApplicationDbContext context,
            IMapper mapper,
            IPrototypeOrdersService prototypeOrderService

        )
        {
            _context = context;
            _mapper = mapper;
            _prototypeOrderService = prototypeOrderService;

        }

        public async Task<Unit> Handle(UpdatePrototypeOrderCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Dto;

            var prototypeOrder = await _context.PrototypeOrders
                .FirstOrDefaultAsync(p => p.Id == dto.Id, cancellationToken);

            if (prototypeOrder == null)
                throw new NotFoundException(nameof(PrototypeOrder), dto.Id);

            //var canEdit = _prototypeOrderService.CanEditTestOrder(prototypeOrder, request.LoggedUserEmail, request.IsAdmin);
            //if (!canEdit)
            //    throw new UnauthorizedAccessException("You are not authorized to update this prototype order.");

            // 🔁 Aktualizacja pól głównych
            await _prototypeOrderService.UpdatePrototypeOrderAsync(prototypeOrder, dto, request.IsAdmin);

            // 🔁 Synchronizacja przypisań TestOrderów
            var newTestOrderIds = dto.SelectedTestOrderIds ?? new List<int>();

            // Pobierz wszystkie testy, które mają zostać przypisane
            var testOrdersToAssign = await _context.TestOrders
                .Where(t => newTestOrderIds.Contains(t.Id))
                .ToListAsync(cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
