using FluentAssertions;
using MediatR;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Commands.DeleteObservationAttachment;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.ObservationAttachments.Commands.DeleteObservationAttachment
{
    public class DeleteObservationAttachmentCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCallDeleteAsync_AndReturnUnit()
        {
            // Arrange
            var service = new Mock<IObservationAttachmentService>(MockBehavior.Strict);

            var command = new DeleteObservationAttachmentCommand
            {
                ObservationAttachmentId = 123
            };

            service
                .Setup(s => s.DeleteAsync(command.ObservationAttachmentId, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new DeleteObservationAttachmentCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            service.Verify(s => s.DeleteAsync(command.ObservationAttachmentId, It.IsAny<CancellationToken>()), Times.Once);
            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPropagateException_WhenServiceThrows()
        {
            // Arrange
            var service = new Mock<IObservationAttachmentService>(MockBehavior.Strict);

            var command = new DeleteObservationAttachmentCommand
            {
                ObservationAttachmentId = 999
            };

            service
                .Setup(s => s.DeleteAsync(command.ObservationAttachmentId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Delete failed"));

            var handler = new DeleteObservationAttachmentCommandHandler(service.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Delete failed");

            service.Verify(s => s.DeleteAsync(command.ObservationAttachmentId, It.IsAny<CancellationToken>()), Times.Once);
            service.VerifyNoOtherCalls();
        }
    }
}
