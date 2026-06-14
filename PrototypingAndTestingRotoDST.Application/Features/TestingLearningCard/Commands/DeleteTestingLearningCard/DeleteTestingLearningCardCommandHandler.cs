using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Commands.DeleteObservation;

namespace PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Commands.DeleteTestingLearningCard
{
    public class DeleteTestingLearningCardCommandHandler : IRequestHandler<DeleteTestingLearningCardCommand, Unit>
    {
        private readonly IApplicationDbContext _context;
        private readonly ITestingLearningCardService _testingLearningCardService;

        public DeleteTestingLearningCardCommandHandler(IApplicationDbContext context, ITestingLearningCardService testingLearningCardService)
        {
            _context = context;
            _testingLearningCardService = testingLearningCardService;
        }

        public async Task<Unit> Handle(DeleteTestingLearningCardCommand request, CancellationToken cancellationToken)
        {
            var observation = await _context.TestingLearningCards
                .FirstOrDefaultAsync(a => a.Id == request.TestingLearningCardId, cancellationToken);

            if (observation == null)
                throw new Exception("Observation not found");

            _testingLearningCardService.RemoveTestingLearningCard(observation);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
