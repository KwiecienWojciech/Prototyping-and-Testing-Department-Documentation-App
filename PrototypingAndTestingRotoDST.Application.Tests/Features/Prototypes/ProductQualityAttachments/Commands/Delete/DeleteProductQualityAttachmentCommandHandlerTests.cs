using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using MediatR;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProductQualityAttachments.Commands.Delete;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.ProductQualityAttachments.Commands.Delete
{
    public class DeleteProductQualityAttachmentCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCallServiceDelete_WithProvidedDeletedBy_AndReturnUnit()
        {
            // Arrange
            var service = new Mock<IPrototypeProductQualityAttachmentsService>(MockBehavior.Strict);

            var command = new DeleteProductQualityAttachmentCommand
            {
                ProductQualityAttachmentId = 123,
                DeletedBy = "John Doe"
            };

            service
                .Setup(s => s.DeleteAttachmentAsync(
                    command.ProductQualityAttachmentId,
                    command.DeletedBy!,
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new DeleteProductQualityAttachmentCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            service.Verify(s => s.DeleteAttachmentAsync(
                command.ProductQualityAttachmentId,
                command.DeletedBy!,
                It.IsAny<CancellationToken>()), Times.Once);

            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldCallServiceDelete_WithUnknown_WhenDeletedByIsNull_AndReturnUnit()
        {
            // Arrange
            var service = new Mock<IPrototypeProductQualityAttachmentsService>(MockBehavior.Strict);

            var command = new DeleteProductQualityAttachmentCommand
            {
                ProductQualityAttachmentId = 123,
                DeletedBy = null
            };

            service
                .Setup(s => s.DeleteAttachmentAsync(
                    command.ProductQualityAttachmentId,
                    "Unknown",
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new DeleteProductQualityAttachmentCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            service.Verify(s => s.DeleteAttachmentAsync(
                command.ProductQualityAttachmentId,
                "Unknown",
                It.IsAny<CancellationToken>()), Times.Once);

            service.VerifyNoOtherCalls();
        }
    }
}
