using System.Threading.Tasks;
using PrototypingAndTestingRotoDST.Application.Features.GenerateReport.DTOs;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces.Pdf
{
    public interface ITestOrderPdfGenerator
    {
        Task<byte[]> GenerateAsync(TestOrderReportDto dto);
    }
}
