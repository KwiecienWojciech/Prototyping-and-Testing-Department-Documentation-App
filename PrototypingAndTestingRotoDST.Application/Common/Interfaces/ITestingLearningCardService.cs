using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Commands.CreateTestingLaerningCard;
using PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;


namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces
{
    public interface ITestingLearningCardService
    {
        PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard CreateTestingLearningCard(CreateTestingLearningCardCommand request);

        void RemoveTestingLearningCard(PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard testingLearningCard);

        void UpdateTestingLearningCard(PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.TestingLearningCard testingLearningCard, UpdateTestingLearningCardDto dto);
    }
}
