using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.ResponsiblePeople.Commands.DeleteResponsiblePerson
{
    public class DeleteResponsiblePersonCommandHandler : IRequestHandler<DeleteResponsiblePersonCommand, Unit>
    {
        private readonly IApplicationDbContext _context;

        public DeleteResponsiblePersonCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DeleteResponsiblePersonCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.ResponsiblePeople.FindAsync(new object[] { request.Id }, cancellationToken);

            if (entity != null)
            {
                _context.ResponsiblePeople.Remove(entity);
                await _context.SaveChangesAsync(cancellationToken);
            }

            return Unit.Value;
        }
    }
}
