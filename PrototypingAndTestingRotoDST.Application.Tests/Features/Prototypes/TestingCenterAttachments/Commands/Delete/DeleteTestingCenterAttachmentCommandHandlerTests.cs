using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using MediatR;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.TestingCenterAttachments.Commands.Delete;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.TestingCenterAttachments.Commands.Delete
{
    public class DeleteTestingCenterAttachmentCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCallServiceDeleteAttachmentAsync_WithProvidedDeletedBy_AndReturnUnit()
        {
            // Arrange
            var service = new Mock<IPrototypeTestingCenterAttachmentsService>(MockBehavior.Strict);

            var command = new DeleteTestingCenterAttachmentCommand
            {
                TestingCenterAttachmentId = 123,
                DeletedBy = "user@company.com"
            };

            service
                .Setup(s => s.DeleteAttachmentAsync(
                    command.TestingCenterAttachmentId,
                    command.DeletedBy,
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new DeleteTestingCenterAttachmentCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            service.Verify(s => s.DeleteAttachmentAsync(
                command.TestingCenterAttachmentId,
                command.DeletedBy,
                It.IsAny<CancellationToken>()), Times.Once);

            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldCallServiceDeleteAttachmentAsync_WithUnknown_WhenDeletedByIsNull_AndReturnUnit()
        {
            // Arrange
            var service = new Mock<IPrototypeTestingCenterAttachmentsService>(MockBehavior.Strict);

            var command = new DeleteTestingCenterAttachmentCommand
            {
                TestingCenterAttachmentId = 456,
                DeletedBy = null
            };

            service
                .Setup(s => s.DeleteAttachmentAsync(
                    command.TestingCenterAttachmentId,
                    "Unknown",
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new DeleteTestingCenterAttachmentCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            service.Verify(s => s.DeleteAttachmentAsync(
                command.TestingCenterAttachmentId,
                "Unknown",
                It.IsAny<CancellationToken>()), Times.Once);

            service.VerifyNoOtherCalls();
        }
    }
}
