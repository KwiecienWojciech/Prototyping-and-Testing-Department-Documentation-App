using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using MediatR;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ProcessQualityAttachments.Commands.Delete;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.ProcessQualityAttachments.Commands.Delete
{
    public class DeleteProcessQualityAttachmentCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCallServiceWithProvidedDeletedBy_AndReturnUnit()
        {
            // Arrange
            var service = new Mock<IPrototypeProcessQualityAttachmentsService>(MockBehavior.Strict);

            var command = new DeleteProcessQualityAttachmentCommand
            {
                ProcessQualityAttachmentId = 123,
                DeletedBy = "John Doe"
            };

            service
                .Setup(s => s.DeleteAttachmentAsync(
                    command.ProcessQualityAttachmentId,
                    command.DeletedBy,
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new DeleteProcessQualityAttachmentCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            service.Verify(s => s.DeleteAttachmentAsync(
                    command.ProcessQualityAttachmentId,
                    command.DeletedBy,
                    It.IsAny<CancellationToken>()),
                Times.Once);

            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldUseUnknown_WhenDeletedByIsNull_AndReturnUnit()
        {
            // Arrange
            var service = new Mock<IPrototypeProcessQualityAttachmentsService>(MockBehavior.Strict);

            var command = new DeleteProcessQualityAttachmentCommand
            {
                ProcessQualityAttachmentId = 456,
                DeletedBy = null
            };

            service
                .Setup(s => s.DeleteAttachmentAsync(
                    command.ProcessQualityAttachmentId,
                    "Unknown",
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new DeleteProcessQualityAttachmentCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            service.Verify(s => s.DeleteAttachmentAsync(
                    command.ProcessQualityAttachmentId,
                    "Unknown",
                    It.IsAny<CancellationToken>()),
                Times.Once);

            service.VerifyNoOtherCalls();
        }
    }
}
