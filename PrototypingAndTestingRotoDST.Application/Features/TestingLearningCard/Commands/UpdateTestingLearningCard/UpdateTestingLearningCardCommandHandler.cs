using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Exceptions;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Commands.UpdateObservation;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Commands.UpdateTestingLearningCard
{
    public class UpdateTestingLearningCardCommandHandler : IRequestHandler<UpdateTestingLearningCardCommand, TestingLearningCardDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly ITestingLearningCardService _testingLearningCardService;
        private readonly IMapper _mapper;

        public UpdateTestingLearningCardCommandHandler(
            IApplicationDbContext context,
            ITestingLearningCardService testingLearningCardService,
            IMapper mapper)
        {
            _context = context;
            _testingLearningCardService = testingLearningCardService;
            _mapper = mapper;
        }

        public async Task<TestingLearningCardDto> Handle(UpdateTestingLearningCardCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Dto;

            var testingLearningCard = await _context.TestingLearningCards
                .FirstOrDefaultAsync(o => o.Id == dto.Id, cancellationToken);

            if (testingLearningCard == null)
                throw new NotFoundException(nameof(PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard), dto.Id);

            _testingLearningCardService.UpdateTestingLearningCard(testingLearningCard, dto);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<TestingLearningCardDto>(testingLearningCard);
        }
    }
}
