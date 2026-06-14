using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservationAttachments.Commands.Upload;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservationAttachments.Dtos;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.PrototypeGeneralObservationAttachments.Commands.Upload
{
    public class UploadPrototypeGeneralObservationAttachmentCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCallUploadAsync_WithMappedArguments_AndReturnDto()
        {
            // Arrange
            var service = new Mock<IPrototypeGeneralObservationAttachmentService>(MockBehavior.Strict);

            var file = CreateFormFile("go.txt", "hello");

            var command = new UploadPrototypeGeneralObservationAttachmentCommand
            {
                File = file,
                GeneralObservationId = 55,
                Description = "Some description"
            };

            var returnedDto = new PrototypeGeneralObservationAttachmentDto
            {
                Id = 10,
                PrototypeGeneralObservationId = command.GeneralObservationId,
                FileName = "go.txt",
                BlobUri = "https://storage/general/go.txt",
                Description = "Some description",
                UploadedAt = new DateTime(2026, 1, 21, 10, 0, 0),
                UploadedBy = "John Doe"
            };

            service
                .Setup(s => s.UploadAsync(
                    command.File,
                    command.GeneralObservationId,
                    command.Description!,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(returnedDto);

            var handler = new UploadPrototypeGeneralObservationAttachmentCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(returnedDto);

            service.Verify(s => s.UploadAsync(
                command.File,
                command.GeneralObservationId,
                command.Description!,
                It.IsAny<CancellationToken>()), Times.Once);

            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPassEmptyString_WhenDescriptionIsNull()
        {
            // Arrange
            var service = new Mock<IPrototypeGeneralObservationAttachmentService>(MockBehavior.Strict);

            var file = CreateFormFile("go.txt", "hello");

            var command = new UploadPrototypeGeneralObservationAttachmentCommand
            {
                File = file,
                GeneralObservationId = 55,
                Description = null
            };

            var returnedDto = new PrototypeGeneralObservationAttachmentDto
            {
                Id = 10,
                PrototypeGeneralObservationId = command.GeneralObservationId,
                FileName = "go.txt",
                BlobUri = "https://storage/general/go.txt",
                Description = string.Empty,
                UploadedAt = new DateTime(2026, 1, 21, 10, 0, 0),
                UploadedBy = "John Doe"
            };

            service
                .Setup(s => s.UploadAsync(
                    command.File,
                    command.GeneralObservationId,
                    string.Empty,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(returnedDto);

            var handler = new UploadPrototypeGeneralObservationAttachmentCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(returnedDto);

            service.Verify(s => s.UploadAsync(
                command.File,
                command.GeneralObservationId,
                string.Empty,
                It.IsAny<CancellationToken>()), Times.Once);

            service.VerifyNoOtherCalls();
        }

        // Helpers
        private static IFormFile CreateFormFile(string fileName, string content)
        {
            // // Create a fake file in memory
            var bytes = System.Text.Encoding.UTF8.GetBytes(content);
            var stream = new MemoryStream(bytes);

            return new FormFile(stream, 0, stream.Length, "file", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = "text/plain"
            };
        }
    }
}
