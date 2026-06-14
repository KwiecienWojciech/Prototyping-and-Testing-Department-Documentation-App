using FluentAssertions;
using MediatR;
using Moq;
using PrototypingAndTestingRotoDST.Application.Attachments.Commands.DeleteAttachment;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Attachments.Commands.DeleteAttachment
{
    public class DeleteAttachmentCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCallDeleteAttachmentAsync_AndReturnUnit()
        {
            // Arrange
            var attachmentService = new Mock<IAttachmentService>(MockBehavior.Strict);

            var command = new DeleteAttachmentCommand
            {
                AttachmentId = 123
            };

            attachmentService
                .Setup(s => s.DeleteAttachmentAsync(command.AttachmentId, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new DeleteAttachmentCommandHandler(attachmentService.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            attachmentService.Verify(
                s => s.DeleteAttachmentAsync(command.AttachmentId, It.IsAny<CancellationToken>()),
                Times.Once);

            attachmentService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPropagateException_WhenServiceThrows()
        {
            // Arrange
            var attachmentService = new Mock<IAttachmentService>(MockBehavior.Strict);

            var command = new DeleteAttachmentCommand
            {
                AttachmentId = 999
            };

            attachmentService
                .Setup(s => s.DeleteAttachmentAsync(command.AttachmentId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Delete failed"));

            var handler = new DeleteAttachmentCommandHandler(attachmentService.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Delete failed");

            attachmentService.Verify(
                s => s.DeleteAttachmentAsync(command.AttachmentId, It.IsAny<CancellationToken>()),
                Times.Once);

            attachmentService.VerifyNoOtherCalls();
        }
    }
}
