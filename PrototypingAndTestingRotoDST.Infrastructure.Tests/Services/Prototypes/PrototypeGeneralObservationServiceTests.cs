using System;
using FluentAssertions;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Commands.Create;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using PrototypingAndTestingRotoDST.Infrastructure.Services.Prototypes;
using Xunit;

namespace PrototypingAndTestingRotoDST.Infrastructure.Tests.Services.Prototypes
{
    public class PrototypeGeneralObservationServiceTests
    {
        private readonly PrototypeGeneralObservationService _sut;

        public PrototypeGeneralObservationServiceTests()
        {
            _sut = new PrototypeGeneralObservationService();
        }

        [Fact]
        public void Create_ShouldReturnPopulatedEntity_WhenRequestIsValid()
        {
            // Arrange
            var command = new CreateGeneralObservationCommand
            {
                Name = "Test Observation",
                Observation = "Detailed findings about the prototype",
                PrototypeOrderId = 10
            };
            var email = "john.doe@roto-frank.com";

            // Act
            var result = _sut.Create(command, email);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be(command.Name);
            result.Observation.Should().Be(command.Observation);
            result.PrototypeOrderId.Should().Be(command.PrototypeOrderId);
            result.CreatorEmail.Should().Be(email);
            result.CreatorName.Should().Be("John Doe"); // Zakładając standardowe działanie HumanizeName.FromEmail
            result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void Create_ShouldHandleEmptyEmail_BySettingDefaultValues(string? email)
        {
            // Arrange
            var command = new CreateGeneralObservationCommand
            {
                Name = "Test",
                Observation = "Test",
                PrototypeOrderId = 1
            };

            // Act
            var result = _sut.Create(command, email);

            // Assert
            result.CreatorEmail.Should().Be("unknown@local");
            result.CreatorName.Should().Be("Unknown User");
        }

        [Fact]
        public void UpdateGeneralObservation_ShouldUpdateOnlySpecificFields()
        {
            // Arrange
            var originalEntity = new PrototypeGeneralObservation
            {
                Id = 1,
                Name = "Original Name",
                Observation = "Original Observation",
                CreatorEmail = "original@test.com",
                CreatorName = "Original Creator",
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                PrototypeOrderId = 5
            };

            var updateDto = new UpdateGeneralObservationDto
            {
                Name = "Updated Name",
                Observation = "Updated Observation"
            };

            // Act
            _sut.UpdateGeneralObservation(originalEntity, updateDto);

            // Assert
            originalEntity.Name.Should().Be(updateDto.Name);
            originalEntity.Observation.Should().Be(updateDto.Observation);

            // Te pola nie powinny ulec zmianie
            originalEntity.CreatorEmail.Should().Be("original@test.com");
            originalEntity.CreatorName.Should().Be("Original Creator");
            originalEntity.PrototypeOrderId.Should().Be(5);
        }
    }
}