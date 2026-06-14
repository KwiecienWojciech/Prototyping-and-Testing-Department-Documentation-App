// Infrastructure/Services/QrCodeService.cs
using System.Drawing;
using System.Drawing.Imaging;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using QRCoder;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services
{
    public class QrCodeService : IQrCodeService
    {
        public async Task<byte[]> GenerateLabeledQrCodeAsync(int id, string name, string qrUrl)
        {
            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(qrUrl, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrCodeData);
            var qrBytes = qrCode.GetGraphic(20);

            using var original = new Bitmap(new MemoryStream(qrBytes));

            var font = new Font("Arial", 60, FontStyle.Bold, GraphicsUnit.Pixel);
            string line1 = $"ID: {id}";
            string line2 = $"Name: {name}";

            using var tmpBmp = new Bitmap(1, 1);
            using var gtmp = Graphics.FromImage(tmpBmp);
            var s1 = gtmp.MeasureString(line1, font);
            var s2 = gtmp.MeasureString(line2, font);

            int padding = 20, spacing = 10;
            int finalW = original.Width;
            int finalH = original.Height + (int)s1.Height + (int)s2.Height + spacing + padding;

            using var finalBmp = new Bitmap(finalW, finalH, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(finalBmp))
            {
                g.Clear(Color.White);
                g.DrawImage(original, new Point(0, 0));

                var p1 = new PointF((finalW - s1.Width) / 2, original.Height + padding / 2);
                var p2 = new PointF((finalW - s2.Width) / 2, p1.Y + s1.Height + spacing);

                g.DrawString(line1, font, Brushes.Black, p1);
                g.DrawString(line2, font, Brushes.Black, p2);
            }

            using var ms = new MemoryStream();
            finalBmp.Save(ms, ImageFormat.Png);
            return await Task.FromResult(ms.ToArray());
        }

        // NOWA: ProductId + Name (bez wewnętrznego Id)
        public async Task<byte[]> GenerateLabeledQrCodeWithProductIdAsync(string productId, string name, string qrUrl)
        {
            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(qrUrl, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrCodeData);
            var qrBytes = qrCode.GetGraphic(20);

            using var original = new Bitmap(new MemoryStream(qrBytes));

            var font = new Font("Arial", 60, FontStyle.Bold, GraphicsUnit.Pixel);
            string pid = string.IsNullOrWhiteSpace(productId) ? "N/A" : productId.Trim();
            string line1 = $"Product ID: {pid}";
            string line2 = $"Name: {name ?? "Unnamed"}";

            using var tmpBmp = new Bitmap(1, 1);
            using var gtmp = Graphics.FromImage(tmpBmp);
            var s1 = gtmp.MeasureString(line1, font);
            var s2 = gtmp.MeasureString(line2, font);

            int padding = 20, spacing = 10;
            int finalW = original.Width;
            int finalH = original.Height + (int)s1.Height + (int)s2.Height + spacing + padding;

            using var finalBmp = new Bitmap(finalW, finalH, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(finalBmp))
            {
                g.Clear(Color.White);
                g.DrawImage(original, new Point(0, 0));

                var p1 = new PointF((finalW - s1.Width) / 2, original.Height + padding / 2);
                var p2 = new PointF((finalW - s2.Width) / 2, p1.Y + s1.Height + spacing);

                g.DrawString(line1, font, Brushes.Black, p1);
                g.DrawString(line2, font, Brushes.Black, p2);
            }

            using var ms = new MemoryStream();
            finalBmp.Save(ms, ImageFormat.Png);
            return await Task.FromResult(ms.ToArray());
        }
    }
}
