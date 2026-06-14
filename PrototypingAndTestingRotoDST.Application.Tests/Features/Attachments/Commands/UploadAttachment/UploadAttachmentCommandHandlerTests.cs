using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Utils;
using PrototypingAndTestingRotoDST.Application.Features.Attachments.Commands.UploadAttachment;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Attachments.Commands.UploadAttachment
{
    public class UploadAttachmentCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCreateAndUploadAttachment_AndReturnMappedDto()
        {
            // Arrange
            var attachmentService = new Mock<IAttachmentService>(MockBehavior.Strict);
            var currentUser = new Mock<ICurrentUserService>(MockBehavior.Strict);

            var email = "john.doe@company.com";
            var expectedUploadedBy = HumanizeName.FromEmail(email);

            currentUser.SetupGet(x => x.Email).Returns(email);

            var file = CreateFormFile("test.txt", "Hello!");

            var command = new UploadAttachmentCommand
            {
                TestOrderId = 10,
                File = file,
                Description = "Some description"
            };

            var createdAttachment = new Attachment
            {
                Id = 7,
                FileName = "test.txt",
                BlobUri = "https://storage/attachments/test.txt",
                Description = "Some description",
                UploadedAt = new DateTime(2026, 1, 21, 10, 0, 0),
                UploadedBy = expectedUploadedBy,
                TestOrderId = command.TestOrderId,
                TestOrder = null! // Not used by handler
            };

            attachmentService
                .Setup(s => s.CreateAndUploadAsync(
                    command.File,
                    command.TestOrderId,
                    command.Description,
                    expectedUploadedBy,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(createdAttachment);

            var handler = new UploadAttachmentCommandHandler(
                attachmentService.Object,
                currentUser.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(createdAttachment.Id);
            result.FileName.Should().Be(createdAttachment.FileName);
            result.BlobUri.Should().Be(createdAttachment.BlobUri);
            result.Description.Should().Be(createdAttachment.Description ?? string.Empty);
            result.UploadedAt.Should().Be(createdAttachment.UploadedAt);
            result.UploadedBy.Should().Be(createdAttachment.UploadedBy);

            currentUser.VerifyGet(x => x.Email, Times.Once);

            attachmentService.Verify(s => s.CreateAndUploadAsync(
                    command.File,
                    command.TestOrderId,
                    command.Description,
                    expectedUploadedBy,
                    It.IsAny<CancellationToken>()),
                Times.Once);

            attachmentService.VerifyNoOtherCalls();
            currentUser.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPropagateException_WhenAttachmentServiceThrows()
        {
            // Arrange
            var attachmentService = new Mock<IAttachmentService>(MockBehavior.Strict);
            var currentUser = new Mock<ICurrentUserService>(MockBehavior.Strict);

            var email = "john.doe@company.com";
            var expectedUploadedBy = HumanizeName.FromEmail(email);

            currentUser.SetupGet(x => x.Email).Returns(email);

            var command = new UploadAttachmentCommand
            {
                TestOrderId = 10,
                File = CreateFormFile("test.txt", "Hello!"),
                Description = "desc"
            };

            attachmentService
                .Setup(s => s.CreateAndUploadAsync(
                    command.File,
                    command.TestOrderId,
                    command.Description,
                    expectedUploadedBy,
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Upload failed"));

            var handler = new UploadAttachmentCommandHandler(
                attachmentService.Object,
                currentUser.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Upload failed");

            currentUser.VerifyGet(x => x.Email, Times.Once);

            attachmentService.Verify(s => s.CreateAndUploadAsync(
                    command.File,
                    command.TestOrderId,
                    command.Description,
                    expectedUploadedBy,
                    It.IsAny<CancellationToken>()),
                Times.Once);

            attachmentService.VerifyNoOtherCalls();
            currentUser.VerifyNoOtherCalls();
        }

        private static IFormFile CreateFormFile(string fileName, string content)
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes(content);
            var stream = new MemoryStream(bytes);

            // "file" is the form field name.
            var formFile = new FormFile(stream, 0, stream.Length, "file", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = "text/plain"
            };

            return formFile;
        }
    }
}
