using FluentAssertions;
using MediatR;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Commands.DeleteFmeaAttachment;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.FmeaDocuments.Commands.DeleteFmeaAttachment
{
    public class DeleteFmeaAttachmentCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCallDeleteAsync_AndReturnUnit()
        {
            // Arrange
            var service = new Mock<IFmeaAttachmentService>(MockBehavior.Strict);

            var command = new DeleteFmeaAttachmentCommand
            {
                FmeaAttachmentId = 123
            };

            service
                .Setup(s => s.DeleteAsync(command.FmeaAttachmentId, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new DeleteFmeaAttachmentCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            service.Verify(s => s.DeleteAsync(command.FmeaAttachmentId, It.IsAny<CancellationToken>()), Times.Once);
            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPropagateException_WhenServiceThrows()
        {
            // Arrange
            var service = new Mock<IFmeaAttachmentService>(MockBehavior.Strict);

            var command = new DeleteFmeaAttachmentCommand
            {
                FmeaAttachmentId = 999
            };

            service
                .Setup(s => s.DeleteAsync(command.FmeaAttachmentId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Delete failed"));

            var handler = new DeleteFmeaAttachmentCommandHandler(service.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Delete failed");

            service.Verify(s => s.DeleteAsync(command.FmeaAttachmentId, It.IsAny<CancellationToken>()), Times.Once);
            service.VerifyNoOtherCalls();
        }
    }
}
