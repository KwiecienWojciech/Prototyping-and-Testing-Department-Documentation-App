using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Commands.CreateTestingLaerningCard;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Dtos;
using AutoMapper;

namespace PrototypingAndTestingRotoDST.Application.TestingLearningCard.Commands.CreateTestingLaerningCard
{
    public class CreateTestingLearningCardCommandHandler : IRequestHandler<CreateTestingLearningCardCommand, TestingLearningCardDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly ITestingLearningCardService _testingLearningCardService;
        private readonly IMapper _mapper;

        public CreateTestingLearningCardCommandHandler(
            IApplicationDbContext context,
            ITestingLearningCardService testingLearningCardService,
            IMapper mapper)
        {
            _context = context;
            _testingLearningCardService = testingLearningCardService;
            _mapper = mapper;
        }

        public async Task<TestingLearningCardDto> Handle(CreateTestingLearningCardCommand request, CancellationToken cancellationToken)
        {
            // Tworzymy encję za pomocą serwisu domenowego
            var entity = _testingLearningCardService.CreateTestingLearningCard(request);

            // Dodajemy do kontekstu i zapisujemy
            _context.TestingLearningCards.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            // Mapujemy encję do DTO i zwracamy
            return _mapper.Map<TestingLearningCardDto>(entity);
        }

      
    }
}
