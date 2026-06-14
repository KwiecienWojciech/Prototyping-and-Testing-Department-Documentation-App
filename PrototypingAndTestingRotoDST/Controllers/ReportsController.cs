using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Features.GenerateReport.Commands.GenerateReport;

namespace PrototypingAndTestingRotoDST.Controllers
{
    public class ReportsController : Controller
    {
        private readonly IMediator _mediator;

        public ReportsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Generate(int testOrderId)
        {
            await _mediator.Send(new GenerateTestOrderReportCommand(testOrderId));
            return RedirectToAction("Edit", "TestOrders", new { id = testOrderId });
        }
    }
}
