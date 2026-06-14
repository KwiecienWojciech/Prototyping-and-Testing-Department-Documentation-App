using FluentAssertions;
using MediatR;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Services;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Commands.Delete;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Risks.Commands.Delete
{
    public class DeleteRiskCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCallDeleteRiskAsync_AndReturnUnit()
        {
            // Arrange
            var service = new Mock<IRiskService>(MockBehavior.Strict);

            var command = new DeleteRiskCommand
            {
                RiskId = 123
            };

            service
                .Setup(s => s.DeleteRiskAsync(command.RiskId, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new DeleteRiskCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            service.Verify(s => s.DeleteRiskAsync(command.RiskId, It.IsAny<CancellationToken>()), Times.Once);
            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPropagateException_WhenServiceThrows()
        {
            // Arrange
            var service = new Mock<IRiskService>(MockBehavior.Strict);

            var command = new DeleteRiskCommand
            {
                RiskId = 999
            };

            service
                .Setup(s => s.DeleteRiskAsync(command.RiskId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Delete failed"));

            var handler = new DeleteRiskCommandHandler(service.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Delete failed");

            service.Verify(s => s.DeleteRiskAsync(command.RiskId, It.IsAny<CancellationToken>()), Times.Once);
            service.VerifyNoOtherCalls();
        }
    }
}
