using System;
using System.Threading.Tasks;
using FluentAssertions;
using PrototypingAndTestingRotoDST.Infrastructure.Services;
using Xunit;

namespace PrototypingAndTestingRotoDST.Infrastructure.Tests.Services
{
    public class QrCodeServiceTests
    {
        [Fact]
        public async Task GenerateLabeledQrCodeAsync_ShouldReturnNonEmptyPngBytes()
        {
            var sut = new QrCodeService();

            var bytes = await sut.GenerateLabeledQrCodeAsync(
                id: 123,
                name: "Test Name",
                qrUrl: "https://example.com/qr/123"
            );

            bytes.Should().NotBeNull();
            bytes.Length.Should().BeGreaterThan(0);

            // PNG signature: 89 50 4E 47 0D 0A 1A 0A
            bytes[0].Should().Be(0x89);
            bytes[1].Should().Be(0x50);
            bytes[2].Should().Be(0x4E);
            bytes[3].Should().Be(0x47);
            bytes[4].Should().Be(0x0D);
            bytes[5].Should().Be(0x0A);
            bytes[6].Should().Be(0x1A);
            bytes[7].Should().Be(0x0A);
        }

        [Fact]
        public async Task GenerateLabeledQrCodeWithProductIdAsync_ShouldReturnNonEmptyPngBytes()
        {
            var sut = new QrCodeService();

            var bytes = await sut.GenerateLabeledQrCodeWithProductIdAsync(
                productId: "00001",
                name: "Prototype X",
                qrUrl: "https://example.com/qr/p/00001"
            );

            bytes.Should().NotBeNull();
            bytes.Length.Should().BeGreaterThan(0);

            // PNG signature
            bytes[0].Should().Be(0x89);
            bytes[1].Should().Be(0x50);
            bytes[2].Should().Be(0x4E);
            bytes[3].Should().Be(0x47);
            bytes[4].Should().Be(0x0D);
            bytes[5].Should().Be(0x0A);
            bytes[6].Should().Be(0x1A);
            bytes[7].Should().Be(0x0A);
        }

        [Fact]
        public async Task GenerateLabeledQrCodeWithProductIdAsync_ShouldHandleNullOrWhitespaceProductId_AndStillReturnPng()
        {
            var sut = new QrCodeService();

            var bytes = await sut.GenerateLabeledQrCodeWithProductIdAsync(
                productId: "   ",
                name: null,
                qrUrl: "https://example.com/qr/p/na"
            );

            bytes.Should().NotBeNull();
            bytes.Length.Should().BeGreaterThan(0);

            // PNG signature
            bytes[0].Should().Be(0x89);
            bytes[1].Should().Be(0x50);
            bytes[2].Should().Be(0x4E);
            bytes[3].Should().Be(0x47);
            bytes[4].Should().Be(0x0D);
            bytes[5].Should().Be(0x0A);
            bytes[6].Should().Be(0x1A);
            bytes[7].Should().Be(0x0A);
        }
    }
}
