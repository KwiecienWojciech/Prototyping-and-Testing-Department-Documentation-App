using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Pdf;
using PrototypingAndTestingRotoDST.Application.Features.GenerateReport.DTOs;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services
{
    public class TestOrderReportService : ITestOrderReportService
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ITestOrderPdfGenerator _pdfGenerator;
        private readonly IAzureBlobService _blobService;

        public TestOrderReportService(
            IApplicationDbContext context,
            IMapper mapper,
            ITestOrderPdfGenerator pdfGenerator,
            IAzureBlobService blobService)
        {
            _context = context;
            _mapper = mapper;
            _pdfGenerator = pdfGenerator;
            _blobService = blobService;
        }

        public async Task GenerateAndUploadReportAsync(int testOrderId, CancellationToken cancellationToken)
        {
            var testOrder = await _context.TestOrders
                .Include(t => t.Project)
                .Include(t => t.Observations)
                .Include(t => t.Report)
                .FirstAsync(t => t.Id == testOrderId, cancellationToken);

            var dto = _mapper.Map<TestOrderReportDto>(testOrder);
            var pdfBytes = await _pdfGenerator.GenerateAsync(dto);

            var safeName = string.Concat(testOrder.Name?.Where(c => !Path.GetInvalidFileNameChars().Contains(c)) ?? "Unnamed");
            var fileName = $"{testOrder.Id}_{safeName}_Report.pdf";
            var folder = $"testorder_{testOrder.Id}/report";

            if (testOrder.Report != null && !string.IsNullOrEmpty(testOrder.Report.BlobPath))
            {
                await _blobService.DeleteAsync(testOrder.Report.BlobPath, customContainer: null);


            }

            var fileUri = await _blobService.UploadAsync(
                new MemoryStream(pdfBytes),
                fileName,
                folder,
                contentType: "application/pdf"
            );

            if (testOrder.Report == null)
            {
                testOrder.Report = new TestOrderReport
                {
                    TestOrderId = testOrder.Id
                };
            }

            testOrder.Report.Name = fileName;
            testOrder.Report.BlobPath = fileUri;
            testOrder.Report.CreatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
