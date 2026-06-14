using AutoMapper;
using FluentAssertions;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ComponentQualityLinks.Commands.Create;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ComponentQualityLinks.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.ComponentQualityLinks.Commands.Create
{
    public class ComponentQualityLinkCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldMapCommandToEntity_CallCreateAsync_AndReturnMappedDto()
        {
            // Arrange
            var service = new Mock<IComponentQualityLinkService>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var command = new ComponentQualityLinkCommand
            {
                Description = "Doc link",
                Url = "https://example.com",
                PrototypeOrderId = 10
            };

            var mappedEntity = new ComponentQualityLink
            {
                Description = command.Description,
                Url = command.Url,
                PrototypeOrderId = command.PrototypeOrderId
            };

            var persistedEntity = new ComponentQualityLink
            {
                Id = 123,
                Description = command.Description,
                Url = command.Url,
                PrototypeOrderId = command.PrototypeOrderId
            };

            mapper.Setup(m => m.Map<ComponentQualityLink>(command))
                  .Returns(mappedEntity);

            service.Setup(s => s.CreateAsync(mappedEntity, It.IsAny<CancellationToken>()))
                   .ReturnsAsync(persistedEntity);

            var expectedDto = new ComponentQualityLinkDto(); // if ComponentQualityLinkDto has required props, paste it and I will fill 1:1

            mapper.Setup(m => m.Map<ComponentQualityLinkDto>(persistedEntity))
                  .Returns(expectedDto);

            var handler = new ComponentQualityLinkCommandHandler(service.Object, mapper.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeSameAs(expectedDto);

            mapper.Verify(m => m.Map<ComponentQualityLink>(command), Times.Once);
            service.Verify(s => s.CreateAsync(mappedEntity, It.IsAny<CancellationToken>()), Times.Once);
            mapper.Verify(m => m.Map<ComponentQualityLinkDto>(persistedEntity), Times.Once);

            service.VerifyNoOtherCalls();
            mapper.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPropagateException_WhenServiceThrows()
        {
            // Arrange
            var service = new Mock<IComponentQualityLinkService>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var command = new ComponentQualityLinkCommand
            {
                Description = "Doc link",
                Url = "https://example.com",
                PrototypeOrderId = 10
            };

            var mappedEntity = new ComponentQualityLink
            {
                Description = command.Description,
                Url = command.Url,
                PrototypeOrderId = command.PrototypeOrderId
            };

            mapper.Setup(m => m.Map<ComponentQualityLink>(command))
                  .Returns(mappedEntity);

            service.Setup(s => s.CreateAsync(mappedEntity, It.IsAny<CancellationToken>()))
                   .ThrowsAsync(new InvalidOperationException("Create failed"));

            var handler = new ComponentQualityLinkCommandHandler(service.Object, mapper.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Create failed");

            mapper.Verify(m => m.Map<ComponentQualityLink>(command), Times.Once);
            service.Verify(s => s.CreateAsync(mappedEntity, It.IsAny<CancellationToken>()), Times.Once);

            // No DTO mapping expected (service threw)
            mapper.Verify(m => m.Map<ComponentQualityLinkDto>(It.IsAny<ComponentQualityLink>()), Times.Never);

            service.VerifyNoOtherCalls();
            mapper.VerifyNoOtherCalls();
        }
    }
}
