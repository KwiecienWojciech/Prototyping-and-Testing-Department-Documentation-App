using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Commands.UploadObservationAttachment;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Handlers;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.ObservationAttachments.Commands.UploadObservationAttachment
{
    public class UploadObservationAttachmentCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCallUploadAsync_AndReturnDto()
        {
            // Arrange
            var service = new Mock<IObservationAttachmentService>(MockBehavior.Strict);

            var file = CreateFormFile("obs_doc.txt", "Hello Observation!");

            var command = new UploadObservationAttachmentCommand
            {
                ObservationId = 12,
                File = file,
                Description = "Doc description"
            };

            var expected = new ObservationAttachmentDto
            {
                Id = 1,
                FileName = "obs_doc.txt",
                BlobUri = "https://storage/observations/obs_doc.txt",
                Description = "Doc description"
            };

            service
                .Setup(s => s.UploadAsync(
                    command.File,
                    command.ObservationId,
                    command.Description,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            var handler = new UploadObservationAttachmentCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeSameAs(expected);

            service.Verify(s => s.UploadAsync(
                    command.File,
                    command.ObservationId,
                    command.Description,
                    It.IsAny<CancellationToken>()),
                Times.Once);

            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPropagateException_WhenServiceThrows()
        {
            // Arrange
            var service = new Mock<IObservationAttachmentService>(MockBehavior.Strict);

            var command = new UploadObservationAttachmentCommand
            {
                ObservationId = 12,
                File = CreateFormFile("obs_doc.txt", "Hello Observation!"),
                Description = "Doc description"
            };

            service
                .Setup(s => s.UploadAsync(
                    command.File,
                    command.ObservationId,
                    command.Description,
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Upload failed"));

            var handler = new UploadObservationAttachmentCommandHandler(service.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Upload failed");

            service.Verify(s => s.UploadAsync(
                    command.File,
                    command.ObservationId,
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
