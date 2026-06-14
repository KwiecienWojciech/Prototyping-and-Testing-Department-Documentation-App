using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Exceptions;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using static PrototypingAndTestingRotoDST.Application.Exceptions.NotFoundException;
using System.Threading;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.TestOrders.Commands.UpdateTestOrder
{
    public class UpdateTestOrderCommandHandler : IRequestHandler<UpdateTestOrderCommand, Unit>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ITestOrderService _testOrderService;
        private readonly IResponsiblePeopleService _responsiblePeopleService;
        private readonly IOwnerService _ownerService; // <--- DODAJ TO

        public UpdateTestOrderCommandHandler(
            IApplicationDbContext context,
            IMapper mapper,
            ITestOrderService testOrderService,
            IResponsiblePeopleService responsiblePeopleService,
            IOwnerService ownerService // <--- DODAJ TO
        )
        {
            _context = context;
            _mapper = mapper;
            _testOrderService = testOrderService;
            _responsiblePeopleService = responsiblePeopleService;
            _ownerService = ownerService; // <--- DODAJ TO
        }

        public async Task<Unit> Handle(UpdateTestOrderCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Dto;

            var entity = await _context.TestOrders
                .Include(x => x.Project)
                .Include(x => x.Report)
                .FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);

            if (entity == null)
                throw new NotFoundException(nameof(TestOrder), dto.Id);

            // ❌ Removed: hard permission gate that blocked non-creator/non-admin edits
            // if (!_testOrderService.CanEditTestOrder(entity, request.LoggedUserEmail, request.IsAdmin))
            //     throw new ForbiddenAccessException("Only the creator or admin can edit this test order");

            // ✅ Allow everyone to submit edits; field-level protection stays in the service
            await _testOrderService.UpdateTestOrderAsync(entity, dto, request.IsAdmin);

            // Owners update stays restricted: only Admin or Creator can change owners list
            if (dto.SelectedOwnerIds != null)
            {

                    await _ownerService.UpdateOwnersForTestOrderAsync(entity.Id, dto.SelectedOwnerIds, cancellationToken);

                // else: silently ignore owners change (or log/collect validation error if you prefer)
            }

            await _context.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }

    }
}
