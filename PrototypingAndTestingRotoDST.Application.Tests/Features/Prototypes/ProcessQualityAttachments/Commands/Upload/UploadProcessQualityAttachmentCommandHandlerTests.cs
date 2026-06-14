using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Commands.Upload;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.ProcessQualityAttachments.Commands.Upload
{
    public class UploadProcessQualityAttachmentCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCreateUpload_AndReturnMappedDto()
        {
            // Arrange
            var service = new Mock<IPrototypeProcessQualityAttachmentsService>(MockBehavior.Strict);
            var currentUser = new Mock<ICurrentUserService>(MockBehavior.Strict);

            // IMPORTANT: handler takes email and humanizes it; we only assert we pass correct "uploadedBy" to service.
            // If your HumanizeName.FromEmail("john.doe@x.com") returns something else, change expectedUploadedBy.
            var email = "john.doe@rotofrank.com";
            currentUser.SetupGet(x => x.Email).Returns(email);

            var file = CreateFormFile("pq.txt", "hello");

            var command = new UploadProcessQualityAttachmentCommand
            {
                PrototypeOrderId = 10,
                File = file,
                Description = "Some description"
            };

            // If your HumanizeName.FromEmail works differently, update this expected value
            var expectedUploadedBy = "John Doe";

            var createdEntity = new ProcessQualityAttachment
            {
                Id = 7,
                FileName = "pq.txt",
                BlobUri = "https://storage/attachments/pq.txt",
                Description = "Some description",
                UploadedAt = new DateTime(2026, 1, 21, 10, 0, 0),
                PrototypeOrderId = command.PrototypeOrderId,
                PrototypeOrder = null!, // not used by handler
                UploadedBy = expectedUploadedBy
            };

            service
                .Setup(s => s.CreateAndUploadAsync(
                    command.File,
                    command.PrototypeOrderId,
                    command.Description,
                    expectedUploadedBy,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(createdEntity);

            var handler = new UploadProcessQualityAttachmentCommandHandler(service.Object, currentUser.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(createdEntity.Id);
            result.FileName.Should().Be(createdEntity.FileName);
            result.BlobUri.Should().Be(createdEntity.BlobUri);
            result.Description.Should().Be(createdEntity.Description);
            result.UploadedAt.Should().Be(createdEntity.UploadedAt);
            result.UploadedBy.Should().Be(createdEntity.UploadedBy);

            currentUser.VerifyGet(x => x.Email, Times.Once);

            service.Verify(s => s.CreateAndUploadAsync(
                command.File,
                command.PrototypeOrderId,
                command.Description,
                expectedUploadedBy,
                It.IsAny<CancellationToken>()), Times.Once);

            service.VerifyNoOtherCalls();
            currentUser.VerifyNoOtherCalls();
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
