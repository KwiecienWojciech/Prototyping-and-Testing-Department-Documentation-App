using FluentAssertions;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Services;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Commands.Create;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Dtos;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Risks.Commands.Create
{
    public class CreateRiskCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCallCreateRiskAsync_AndReturnDto()
        {
            // Arrange
            var service = new Mock<IRiskService>(MockBehavior.Strict);

            var command = new CreateRiskCommand
            {
                RiskName = "Risk A",
                RiskDescription = "Description",
                CurrentRpn = 120,
                TargetRpn = 60,
                TestOrderId = 10
            };

            var expected = new RiskDto(); // if RiskDto has required props, paste it and I will fill 1:1

            service
                .Setup(s => s.CreateRiskAsync(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            var handler = new CreateRiskCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeSameAs(expected);

            service.Verify(s => s.CreateRiskAsync(command, It.IsAny<CancellationToken>()), Times.Once);
            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPropagateException_WhenServiceThrows()
        {
            // Arrange
            var service = new Mock<IRiskService>(MockBehavior.Strict);

            var command = new CreateRiskCommand
            {
                RiskName = "Risk A",
                RiskDescription = "Description",
                CurrentRpn = 120,
                TargetRpn = 60,
                TestOrderId = 10
            };

            service
                .Setup(s => s.CreateRiskAsync(command, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Create failed"));

            var handler = new CreateRiskCommandHandler(service.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Create failed");

            service.Verify(s => s.CreateRiskAsync(command, It.IsAny<CancellationToken>()), Times.Once);
            service.VerifyNoOtherCalls();
        }
    }
}
