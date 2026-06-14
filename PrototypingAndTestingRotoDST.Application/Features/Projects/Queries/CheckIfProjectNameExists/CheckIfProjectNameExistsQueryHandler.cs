using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

namespace PrototypingAndTestingRotoDST.Application.Projects.Queries.CheckIfProjectNameExists
{
    public class CheckIfProjectNameExistsQueryHandler : IRequestHandler<CheckIfProjectNameExistsQuery, bool>
    {
        private readonly IApplicationDbContext _context;

        public CheckIfProjectNameExistsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(CheckIfProjectNameExistsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Projects
                .AnyAsync(p => p.Name == request.Name, cancellationToken);
        }
    }
}
