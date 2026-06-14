using System;
using FluentAssertions;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Commands.AddPrototypeOrder;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes.Enums;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.PrototypeOrders.Commands.AddPrototypeOrder
{
    public class AddPrototypeOrderValidatorTests
    {
        [Fact]
        public void Validate_ShouldPass_WhenDtoIsValid()
        {
            // Arrange
            var validator = new AddPrototypeOrderValidator();

            // Use an actual enum name to avoid mismatch with hardcoded strings
            var validPrototypeType = Enum.GetNames(typeof(PrototypeType))[0];

            var dto = new AddPrototypeOrderDto
            {
                Name = "Prototype A",
                ProductId = "P-001",
                PrototypePurpose = "Purpose",
                PrototypeDescription = "Description",
                PrototypeType = validPrototypeType
            };

            // Act
            var result = validator.Validate(dto);

            // Assert
            result.IsValid.Should().BeTrue();
            result.Errors.Should().BeEmpty();
        }

        [Fact]
        public void Validate_ShouldFail_WhenRequiredFieldsAreEmpty()
        {
            // Arrange
            var validator = new AddPrototypeOrderValidator();

            var dto = new AddPrototypeOrderDto
            {
                Name = "",
                ProductId = "",
                PrototypePurpose = "",
                PrototypeDescription = "",
                PrototypeType = ""
            };

            // Act
            var result = validator.Validate(dto);

            // Assert
            result.IsValid.Should().BeFalse();

            result.Errors.Should().Contain(e => e.PropertyName == nameof(AddPrototypeOrderDto.Name));
            result.Errors.Should().Contain(e => e.PropertyName == nameof(AddPrototypeOrderDto.ProductId));
            result.Errors.Should().Contain(e => e.PropertyName == nameof(AddPrototypeOrderDto.PrototypePurpose));
            result.Errors.Should().Contain(e => e.PropertyName == nameof(AddPrototypeOrderDto.PrototypeDescription));
            result.Errors.Should().Contain(e => e.PropertyName == nameof(AddPrototypeOrderDto.PrototypeType));
        }

        [Fact]
        public void Validate_ShouldFail_WhenPrototypeTypeIsInvalid()
        {
            // Arrange
            var validator = new AddPrototypeOrderValidator();

            var dto = new AddPrototypeOrderDto
            {
                Name = "Prototype A",
                ProductId = "P-001",
                PrototypePurpose = "Purpose",
                PrototypeDescription = "Description",
                PrototypeType = "THIS_IS_NOT_A_VALID_ENUM_VALUE"
            };

            // Act
            var result = validator.Validate(dto);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == nameof(AddPrototypeOrderDto.PrototypeType));
        }

        [Fact]
        public void Validate_ShouldFail_WhenPurposeOrDescriptionTooLong()
        {
            // Arrange
            var validator = new AddPrototypeOrderValidator();

            var validPrototypeType = Enum.GetNames(typeof(PrototypeType))[0];

            var dto = new AddPrototypeOrderDto
            {
                Name = "Prototype A",
                ProductId = "P-001",
                PrototypePurpose = new string('a', 501),      // max 500
                PrototypeDescription = new string('b', 1001), // max 1000
                PrototypeType = validPrototypeType
            };

            // Act
            var result = validator.Validate(dto);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == nameof(AddPrototypeOrderDto.PrototypePurpose));
            result.Errors.Should().Contain(e => e.PropertyName == nameof(AddPrototypeOrderDto.PrototypeDescription));
        }
    }
}
