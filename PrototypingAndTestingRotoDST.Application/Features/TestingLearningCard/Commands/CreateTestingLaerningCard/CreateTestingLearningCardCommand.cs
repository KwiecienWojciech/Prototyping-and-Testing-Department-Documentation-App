using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Commands.CreateTestingLaerningCard
{
    public class CreateTestingLearningCardCommand : IRequest<TestingLearningCardDto>
    {
        public int TestOrderId { get; set; }
        public string? CardCreator { get; set; }    
       
    }

}
