using FluentAssertions;
using MediatR;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ComponentQualityLinks.Commands.Delete;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.ComponentQualityLinks.Commands.Delete
{
    public class DeleteComponentQualityLinkCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCallDeleteAsync_AndReturnUnit_WhenIdIsValid()
        {
            // Arrange
            var service = new Mock<IComponentQualityLinkService>(MockBehavior.Strict);

            var command = new DeleteComponentQualityLinkCommand
            {
                Id = 10
            };

            service.Setup(s => s.DeleteAsync(command.Id, It.IsAny<CancellationToken>()))
                   .Returns(Task.CompletedTask);

            var handler = new DeleteComponentQualityLinkCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            service.Verify(s => s.DeleteAsync(command.Id, It.IsAny<CancellationToken>()), Times.Once);
            service.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-999)]
        public async Task Handle_ShouldThrowArgumentException_WhenIdIsInvalid(int invalidId)
        {
            // Arrange
            var service = new Mock<IComponentQualityLinkService>(MockBehavior.Strict);

            var command = new DeleteComponentQualityLinkCommand
            {
                Id = invalidId
            };

            var handler = new DeleteComponentQualityLinkCommandHandler(service.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>()
                .WithMessage("Invalid link ID.");

            service.Verify(s => s.DeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPropagateException_WhenServiceThrows()
        {
            // Arrange
            var service = new Mock<IComponentQualityLinkService>(MockBehavior.Strict);

            var command = new DeleteComponentQualityLinkCommand
            {
                Id = 10
            };

            service.Setup(s => s.DeleteAsync(command.Id, It.IsAny<CancellationToken>()))
                   .ThrowsAsync(new InvalidOperationException("Delete failed"));

            var handler = new DeleteComponentQualityLinkCommandHandler(service.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Delete failed");

            service.Verify(s => s.DeleteAsync(command.Id, It.IsAny<CancellationToken>()), Times.Once);
            service.VerifyNoOtherCalls();
        }
    }
}
