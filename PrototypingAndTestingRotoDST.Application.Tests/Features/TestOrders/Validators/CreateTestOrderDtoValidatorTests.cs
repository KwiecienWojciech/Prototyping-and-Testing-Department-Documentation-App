using FluentValidation.TestHelper;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.TestOrders.Validators
{
    public class CreateTestOrderDtoValidatorTests
    {
        [Fact]
        public void Should_HaveError_When_NameIsEmpty()
        {
            // Arrange
            var validator = new CreateTestOrderDtoValidator();
            var dto = new CreateTestOrderDto
            {
                Name = "",
                ProjectId = 1,
                Description = "desc",
                EstimatedEndDate = new DateTime(2026, 02, 01)
            };

            // Act
            var result = validator.TestValidate(dto);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Name);
        }

        [Fact]
        public void Should_HaveError_When_ProjectIdIsEmpty()
        {
            // Arrange
            var validator = new CreateTestOrderDtoValidator();
            var dto = new CreateTestOrderDto
            {
                Name = "Name",
                ProjectId = 0,
                Description = "desc",
                EstimatedEndDate = new DateTime(2026, 02, 01)
            };

            // Act
            var result = validator.TestValidate(dto);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.ProjectId);
        }

        [Fact]
        public void Should_HaveError_When_DescriptionIsEmpty()
        {
            // Arrange
            var validator = new CreateTestOrderDtoValidator();
            var dto = new CreateTestOrderDto
            {
                Name = "Name",
                ProjectId = 1,
                Description = "",
                EstimatedEndDate = new DateTime(2026, 02, 01)
            };

            // Act
            var result = validator.TestValidate(dto);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Description);
        }

        [Fact]
        public void Should_HaveError_When_EstimatedEndDateIsEmpty()
        {
            // Arrange
            var validator = new CreateTestOrderDtoValidator();
            var dto = new CreateTestOrderDto
            {
                Name = "Name",
                ProjectId = 1,
                Description = "desc",
                EstimatedEndDate = null
            };

            // Act
            var result = validator.TestValidate(dto);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.EstimatedEndDate);
        }

        [Fact]
        public void Should_NotHaveErrors_When_DtoIsValid()
        {
            // Arrange
            var validator = new CreateTestOrderDtoValidator();
            var dto = new CreateTestOrderDto
            {
                Name = "Name",
                ProjectId = 1,
                Description = "desc",
                EstimatedEndDate = new DateTime(2026, 02, 01)
            };

            // Act
            var result = validator.TestValidate(dto);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
