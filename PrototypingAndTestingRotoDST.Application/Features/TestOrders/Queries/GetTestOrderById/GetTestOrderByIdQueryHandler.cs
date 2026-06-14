using AutoMapper;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Features.TestOrders.Dtos;

public class GetTestOrderByIdQueryHandler : IRequestHandler<GetTestOrderByIdQuery, TestOrderDetailsDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetTestOrderByIdQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<TestOrderDetailsDto> Handle(GetTestOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _context.TestOrders
            .Include(x => x.Project)
            .Include(x => x.Attachments)
            .Include(x => x.Report)
            .Include(x => x.Observations)
                .ThenInclude(o => o.ObservationAttachments)
            .Include(x => x.TestOrderOwners)
                .ThenInclude(o => o.Owner)
            .Include(x => x.Risks)
            .Include(x => x.Fmeas)
                .ThenInclude(f => f.Attachments)
            .Include(x => x.Fmeas)
                .ThenInclude(f => f.Links)
            .Include(x => x.TestingLearningCards)
                .ThenInclude(tlc => tlc.PrototypeOrder)
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        return _mapper.Map<TestOrderDetailsDto>(entity);
    }



}
