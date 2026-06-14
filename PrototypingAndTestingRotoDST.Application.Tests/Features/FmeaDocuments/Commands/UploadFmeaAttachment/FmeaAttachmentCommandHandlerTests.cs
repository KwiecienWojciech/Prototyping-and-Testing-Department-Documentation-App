using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Commands.UploadFmeaAttachment;
using PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Dtos;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.FmeaDocuments.Commands.UploadFmeaAttachment
{
    public class FmeaAttachmentCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCallUploadAsync_AndReturnDto()
        {
            // Arrange
            var service = new Mock<IFmeaAttachmentService>(MockBehavior.Strict);

            var file = CreateFormFile("fmea_doc.txt", "Hello FMEA!");

            var command = new UploadFmeaAttachmentCommand
            {
                FmeaId = 12,
                File = file,
                Description = "Doc description"
            };

            var expected = new FmeaAttachmentDto
            {
                Id = 1,
                FileName = "fmea_doc.txt",
                BlobUri = "https://storage/fmea/fmea_doc.txt",
                Description = "Doc description"
            };

            service
                .Setup(s => s.UploadAsync(
                    command.File,
                    command.FmeaId,
                    command.Description,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            var handler = new FmeaAttachmentCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeSameAs(expected);

            service.Verify(s => s.UploadAsync(
                    command.File,
                    command.FmeaId,
                    command.Description,
                    It.IsAny<CancellationToken>()),
                Times.Once);

            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPropagateException_WhenServiceThrows()
        {
            // Arrange
            var service = new Mock<IFmeaAttachmentService>(MockBehavior.Strict);

            var command = new UploadFmeaAttachmentCommand
            {
                FmeaId = 12,
                File = CreateFormFile("fmea_doc.txt", "Hello FMEA!"),
                Description = "Doc description"
            };

            service
                .Setup(s => s.UploadAsync(
                    command.File,
                    command.FmeaId,
                    command.Description,
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Upload failed"));

            var handler = new FmeaAttachmentCommandHandler(service.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Upload failed");

            service.Verify(s => s.UploadAsync(
                    command.File,
                    command.FmeaId,
                    command.Description,
                    It.IsAny<CancellationToken>()),
                Times.Once);

            service.VerifyNoOtherCalls();
        }

        private static IFormFile CreateFormFile(string fileName, string content)
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes(content);
            var stream = new MemoryStream(bytes);

            var formFile = new FormFile(stream, 0, stream.Length, "file", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = "text/plain"
            };

            return formFile;
        }
    }
}
