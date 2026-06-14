using FluentAssertions;
using MediatR;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.FmeaLinks.Commands.DeleteFmeaLink;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.FmeaLinks.Commands.DeleteFmeaLink
{
    public class DeleteFmeaLinkCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCallRemoveAsync_AndReturnUnit()
        {
            // Arrange
            var service = new Mock<IFmeaLinkService>(MockBehavior.Strict);

            var command = new DeleteFmeaLinkCommand
            {
                FmeaLinkId = 123
            };

            service
                .Setup(s => s.RemoveAsync(command.FmeaLinkId, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new DeleteFmeaLinkCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            service.Verify(s => s.RemoveAsync(command.FmeaLinkId, It.IsAny<CancellationToken>()), Times.Once);
            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPropagateException_WhenServiceThrows()
        {
            // Arrange
            var service = new Mock<IFmeaLinkService>(MockBehavior.Strict);

            var command = new DeleteFmeaLinkCommand
            {
                FmeaLinkId = 999
            };

            service
                .Setup(s => s.RemoveAsync(command.FmeaLinkId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Remove failed"));

            var handler = new DeleteFmeaLinkCommandHandler(service.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Remove failed");

            service.Verify(s => s.RemoveAsync(command.FmeaLinkId, It.IsAny<CancellationToken>()), Times.Once);
            service.VerifyNoOtherCalls();
        }
    }
}
