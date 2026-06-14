using System;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using FluentAssertions;
using MediatR;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Commands.Create;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.PrototypeGeneralObservations.Commands.Create
{
    public class CreateGeneralObservationCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCreateEntity_AddToContext_SaveChanges_AndReturnMappedDto()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var service = new Mock<IPrototypeGeneralObservationService>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);
            var currentUser = new Mock<ICurrentUserService>(MockBehavior.Strict);

            var email = "john.doe@rotofrank.com";
            currentUser.SetupGet(x => x.Email).Returns(email);

            var command = new CreateGeneralObservationCommand
            {
                Name = "Obs name",
                Observation = "Some observation",
                PrototypeOrderId = 99
            };

            // Real entity (domain) - adjust fields if your entity differs
            var createdEntity = new PrototypeGeneralObservation
            {
                Id = 123,
                Name = command.Name,
                Observation = command.Observation,
                CreatedAt = new DateTime(2026, 1, 21, 10, 0, 0),
                PrototypeOrderId = command.PrototypeOrderId,
                CreatorEmail = email,
                CreatorName = "John Doe"
            };

            service
                .Setup(s => s.Create(command, email))
                .Returns(createdEntity);

            // DbSet mock (we only need Add)
            var generalObsSet = new Mock<Microsoft.EntityFrameworkCore.DbSet<PrototypeGeneralObservation>>();
            context.SetupGet(x => x.PrototypeGeneralObservations).Returns(generalObsSet.Object);

            generalObsSet
                .Setup(s => s.Add(createdEntity));

            context
                .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var mappedDto = new GeneralObservationDto
            {
                Id = createdEntity.Id,
                Name = createdEntity.Name,
                Observation = createdEntity.Observation,
                CreatedAt = createdEntity.CreatedAt,
                PrototypeOrderId = createdEntity.PrototypeOrderId,
                CreatorEmail = createdEntity.CreatorEmail,
                CreatorName = createdEntity.CreatorName
            };

            mapper
                .Setup(m => m.Map<GeneralObservationDto>(createdEntity))
                .Returns(mappedDto);

            var handler = new CreateGeneralObservationCommandHandler(
                context.Object,
                service.Object,
                mapper.Object,
                currentUser.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(mappedDto);

            currentUser.VerifyGet(x => x.Email, Times.Once);

            service.Verify(s => s.Create(command, email), Times.Once);

            generalObsSet.Verify(s => s.Add(createdEntity), Times.Once);

            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            mapper.Verify(m => m.Map<GeneralObservationDto>(createdEntity), Times.Once);

            context.VerifyNoOtherCalls();
            service.VerifyNoOtherCalls();
            mapper.VerifyNoOtherCalls();
            currentUser.VerifyNoOtherCalls();
        }
    }
}
