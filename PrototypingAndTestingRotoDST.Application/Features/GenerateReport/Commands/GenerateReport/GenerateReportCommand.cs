using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.GenerateReport.Commands.GenerateReport
{
    public class GenerateTestOrderReportCommand : IRequest<Unit>
    {
        public int TestOrderId { get; }

        public GenerateTestOrderReportCommand(int testOrderId)
        {
            TestOrderId = testOrderId;
        }
    }
}
