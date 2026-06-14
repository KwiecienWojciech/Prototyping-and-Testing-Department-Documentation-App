using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.TestingLearningCard.Dtos
{
    public class DeleteTestingLearningCardDto
    {
        public int TestingLearningCardId { get; set; }
        public int TestOrderId { get; set; }
    }
}
