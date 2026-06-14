using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Commands.UpdateTestingLearningCard
{
    public class UpdateTestingLearningCardCommand : IRequest<TestingLearningCardDto>
    {
        public UpdateTestingLearningCardDto Dto { get; set; }
    }
}
