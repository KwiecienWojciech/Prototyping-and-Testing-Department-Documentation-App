using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Commands.DeleteTestingLearningCard
{
    public class DeleteTestingLearningCardCommand : IRequest<Unit>
    {
        public int TestingLearningCardId { get; set; }
    }
}
