using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Pdf;
using PrototypingAndTestingRotoDST.Application.Features.GenerateReport.DTOs;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services
{
    public class TestOrderPdfGeneratorService : ITestOrderPdfGenerator
    {
        public async Task<byte[]> GenerateAsync(TestOrderReportDto dto)
        {
            using var stream = new MemoryStream();
            var document = new PdfDocument();
            var page = document.AddPage();
            var gfx = XGraphics.FromPdfPage(page);

            var fontTitle = new XFont("Arial", 16, XFontStyle.Bold);
            var font = new XFont("Arial", 11);
            double y = 40;

            void Draw(string label, string? value)
            {
                var displayValue = string.IsNullOrWhiteSpace(value) ? "-" : value;
                gfx.DrawString($"{label}: {displayValue}", font, XBrushes.Black, new XPoint(40, y));
                y += 18;
            }

            gfx.DrawString($"Test Order Report - ID #{dto.Id}", fontTitle, XBrushes.Black, new XPoint(40, y));
            y += 30;

            Draw("Name", dto.Name);
            Draw("Creator", dto.CreatorName);
            Draw("Email", dto.CreatorEmail);
            Draw("Inspection Characteristic", dto.InspectionCharacteristic);
            Draw("Links", dto.Links);
            Draw("Target", dto.Target);
            Draw("Good Part Condition", dto.GoodPartCondition);
            Draw("Method", dto.Method);
            Draw("Why", dto.Why);
            Draw("Test Object", dto.TestObject);
            Draw("Material", dto.WhatAboutMaterial);
            Draw("Estimated End", dto.EstimatedEndDate?.ToString("yyyy-MM-dd"));
            Draw("Estimated Resources", dto.EstimatedResources);
            Draw("Used Resources", dto.UsedResources);
            Draw("Project", dto.ProjectName);

            y += 20;
            gfx.DrawString("Observations:", fontTitle, XBrushes.Black, new XPoint(40, y));
            y += 25;

            if (dto.Observations.Any())
            {
                foreach (var obs in dto.Observations)
                {
                    if (y > page.Height - 100)
                    {
                        page = document.AddPage();
                        gfx = XGraphics.FromPdfPage(page);
                        y = 40;
                    }

                    var description = string.IsNullOrWhiteSpace(obs.Description) ? "-" : obs.Description;
                    gfx.DrawString($"• {obs.Name} ({obs.CreatedAt:yyyy-MM-dd}): {description}", font, XBrushes.Black, new XPoint(50, y));
                    y += 16;
                }
            }
            else
            {
                gfx.DrawString("No observations available.", font, XBrushes.Black, new XPoint(50, y));
                y += 16;
            }

            document.Save(stream, false);
            return await Task.FromResult(stream.ToArray());
        }
    }
}
