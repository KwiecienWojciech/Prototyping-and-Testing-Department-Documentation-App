using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

namespace PrototypingAndTestingRotoDST.Application.ResponsiblePeople.Queries.GetAllResponsiblePeople
{
    public class GetAllResponsiblePeopleQueryHandler : IRequestHandler<GetAllResponsiblePeopleQuery, List<ResponsiblePersonDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetAllResponsiblePeopleQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<ResponsiblePersonDto>> Handle(GetAllResponsiblePeopleQuery request, CancellationToken cancellationToken)
        {
            return await _context.ResponsiblePeople
                .AsNoTracking()
                .ProjectTo<ResponsiblePersonDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}
