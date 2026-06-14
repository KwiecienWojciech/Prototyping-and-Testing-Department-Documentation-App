using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using MediatR;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservationAttachments.Commands.Delete;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.PrototypeGeneralObservationAttachments.Commands.Delete
{
    public class DeletePrototypeGeneralObservationAttachmentCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCallDeleteAsync_AndReturnUnit()
        {
            // Arrange
            var service = new Mock<IPrototypeGeneralObservationAttachmentService>(MockBehavior.Strict);

            var command = new DeletePrototypeGeneralObservationAttachmentCommand
            {
                PrototypeGeneralObservationAttachmentId = 123
            };

            service
                .Setup(s => s.DeleteAsync(command.PrototypeGeneralObservationAttachmentId, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new DeletePrototypeGeneralObservationAttachmentCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            service.Verify(s => s.DeleteAsync(
                command.PrototypeGeneralObservationAttachmentId,
                It.IsAny<CancellationToken>()), Times.Once);

            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPropagateException_WhenServiceThrows()
        {
            // Arrange
            var service = new Mock<IPrototypeGeneralObservationAttachmentService>(MockBehavior.Strict);

            var command = new DeletePrototypeGeneralObservationAttachmentCommand
            {
                PrototypeGeneralObservationAttachmentId = 123
            };

            service
                .Setup(s => s.DeleteAsync(command.PrototypeGeneralObservationAttachmentId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Delete failed"));

            var handler = new DeletePrototypeGeneralObservationAttachmentCommandHandler(service.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Delete failed");

            service.Verify(s => s.DeleteAsync(
                command.PrototypeGeneralObservationAttachmentId,
                It.IsAny<CancellationToken>()), Times.Once);

            service.VerifyNoOtherCalls();
        }
    }
}
