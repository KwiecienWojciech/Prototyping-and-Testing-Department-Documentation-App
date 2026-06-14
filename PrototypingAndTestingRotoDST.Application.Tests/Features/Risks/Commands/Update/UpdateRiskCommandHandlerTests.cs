using FluentAssertions;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Services;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Commands.Update;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Dtos;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Risks.Commands.Update
{
    public class UpdateRiskCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldMapCommandToUpdateRiskDto_AndCallUpdateRiskAsync_AndReturnDto()
        {
            // Arrange
            var service = new Mock<IRiskService>(MockBehavior.Strict);

            var command = new UpdateRiskCommand
            {
                Id = 10,
                RiskName = "Risk X",
                RiskDescription = "Desc",
                CurrentRpn = 120,
                TargetRpn = 60
            };

            var expected = new RiskDto(); // if RiskDto has required props, paste it and I will fill 1:1

            UpdateRiskDto? capturedDto = null;

            service
                .Setup(s => s.UpdateRiskAsync(It.IsAny<UpdateRiskDto>()))
                .Callback<UpdateRiskDto>(dto => capturedDto = dto)
                .ReturnsAsync(expected);

            var handler = new UpdateRiskCommandHandler(service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeSameAs(expected);

            capturedDto.Should().NotBeNull();
            capturedDto!.Id.Should().Be(command.Id);
            capturedDto.RiskName.Should().Be(command.RiskName);
            capturedDto.RiskDescription.Should().Be(command.RiskDescription);
            capturedDto.CurrentRpn.Should().Be(command.CurrentRpn);
            capturedDto.TargetRpn.Should().Be(command.TargetRpn);

            service.Verify(s => s.UpdateRiskAsync(It.IsAny<UpdateRiskDto>()), Times.Once);
            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPropagateException_WhenServiceThrows()
        {
            // Arrange
            var service = new Mock<IRiskService>(MockBehavior.Strict);

            var command = new UpdateRiskCommand
            {
                Id = 10,
                RiskName = "Risk X",
                RiskDescription = "Desc",
                CurrentRpn = 120,
                TargetRpn = 60
            };

            service
                .Setup(s => s.UpdateRiskAsync(It.IsAny<UpdateRiskDto>()))
                .ThrowsAsync(new InvalidOperationException("Update failed"));

            var handler = new UpdateRiskCommandHandler(service.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Update failed");

            service.Verify(s => s.UpdateRiskAsync(It.IsAny<UpdateRiskDto>()), Times.Once);
            service.VerifyNoOtherCalls();
        }
    }
}
