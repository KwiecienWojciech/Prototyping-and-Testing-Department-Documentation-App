using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.GenerateReport.Commands.GenerateReport;

public class GenerateTestOrderReportCommandHandler : IRequestHandler<GenerateTestOrderReportCommand, Unit>
{
    private readonly ITestOrderReportService _reportService;

    public GenerateTestOrderReportCommandHandler(ITestOrderReportService reportService)
    {
        _reportService = reportService;
    }

    public async Task<Unit> Handle(GenerateTestOrderReportCommand request, CancellationToken cancellationToken)
    {
        await _reportService.GenerateAndUploadReportAsync(request.TestOrderId, cancellationToken);
        return Unit.Value;
    }
}
