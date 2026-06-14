namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces
{
    public interface ITestOrderReportService
    {
        Task GenerateAndUploadReportAsync(int testOrderId, CancellationToken cancellationToken);
    }

}
