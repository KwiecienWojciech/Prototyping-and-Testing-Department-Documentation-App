using FluentAssertions;
using MediatR;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Commands.Delete;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.ManufacturingAttachments.Commands.Delete
{
    public class DeleteManufacturingAttachmentCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCallDeleteAttachmentAsync_WithDeletedByFromRequest_AndReturnUnit()
        {
            // Arrange
            var service = new Mock<IPrototypeManufacturingAttachmentsService>(MockBehavior.Strict);

            var command = new DeleteManufacturingAttachmentCommand
            {
                ManufacturingAttachmentId = 10,
                DeletedBy = "John Doe"
            };

            service.Setup(s => s.DeleteAttachmentAsync(
                    command.ManufacturingAttachmentId,
                    command.DeletedBy!,
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new DeleteManufacturingAttachmentCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            service.Verify(s => s.DeleteAttachmentAsync(
                command.ManufacturingAttachmentId,
                command.DeletedBy!,
                It.IsAny<CancellationToken>()), Times.Once);

            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldFallbackToUnknown_WhenDeletedByIsNull()
        {
            // Arrange
            var service = new Mock<IPrototypeManufacturingAttachmentsService>(MockBehavior.Strict);

            var command = new DeleteManufacturingAttachmentCommand
            {
                ManufacturingAttachmentId = 10,
                DeletedBy = null
            };

            service.Setup(s => s.DeleteAttachmentAsync(
                    command.ManufacturingAttachmentId,
                    "Unknown",
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new DeleteManufacturingAttachmentCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            service.Verify(s => s.DeleteAttachmentAsync(
                command.ManufacturingAttachmentId,
                "Unknown",
                It.IsAny<CancellationToken>()), Times.Once);

            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPropagateException_WhenServiceThrows()
        {
            // Arrange
            var service = new Mock<IPrototypeManufacturingAttachmentsService>(MockBehavior.Strict);

            var command = new DeleteManufacturingAttachmentCommand
            {
                ManufacturingAttachmentId = 10,
                DeletedBy = "John Doe"
            };

            service.Setup(s => s.DeleteAttachmentAsync(
                    command.ManufacturingAttachmentId,
                    command.DeletedBy!,
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Delete failed"));

            var handler = new DeleteManufacturingAttachmentCommandHandler(service.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Delete failed");

            service.Verify(s => s.DeleteAttachmentAsync(
                command.ManufacturingAttachmentId,
                command.DeletedBy!,
                It.IsAny<CancellationToken>()), Times.Once);

            service.VerifyNoOtherCalls();
        }
    }
}
