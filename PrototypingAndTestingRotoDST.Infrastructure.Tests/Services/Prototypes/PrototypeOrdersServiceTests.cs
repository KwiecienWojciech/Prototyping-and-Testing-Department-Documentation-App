using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes.Enums;
using PrototypingAndTestingRotoDST.Infrastructure.Identity;
using PrototypingAndTestingRotoDST.Infrastructure.Services.Prototypes;
using Xunit;

namespace PrototypingAndTestingRotoDST.Infrastructure.Tests.Services.Prototypes
{
    public class PrototypeOrdersServiceTests
    {
        private readonly Mock<IApplicationDbContext> _dbMock;
        private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
        private readonly PrototypeOrdersService _sut;

        public PrototypeOrdersServiceTests()
        {
            _dbMock = new Mock<IApplicationDbContext>();

            // UserManager wymaga rozbudowanego mocka, ponieważ jest klasą, nie interfejsem
            var store = new Mock<IUserStore<ApplicationUser>>();
            _userManagerMock = new Mock<UserManager<ApplicationUser>>(
                store.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            _sut = new PrototypeOrdersService(_dbMock.Object, _userManagerMock.Object);
        }

        [Theory]
        [InlineData("jan.kowalski@rotofrank.com", "Jan Kowalski")]
        [InlineData("ANNA.NOWAK@rotofrank.com", "Anna Nowak")]
        [InlineData("user@otherdomain.com", null)]
        [InlineData("invalid.email", null)]
        public void CreateTestOrder_ShouldFormatCreatorNameCorrectlyFromEmail(string userEmail, string expectedName)
        {
            // Arrange
            var dto = new AddPrototypeOrderDto
            {
                Name = "Test Order",
                PrototypeType = "Concept"
            };

            // Act
            var result = _sut.CreateTestOrder(dto, userEmail);

            // Assert
            result.CreatorName.Should().Be(expectedName);
            result.CreatorEmail.Should().Be(userEmail);
        }

        [Fact]
        public void CreateTestOrder_ShouldFallbackToConcept_WhenTypeIsInvalid()
        {
            // Arrange
            var dto = new AddPrototypeOrderDto
            {
                Name = "Invalid Type Test",
                PrototypeType = "NonExistentType"
            };

            // Act
            var result = _sut.CreateTestOrder(dto, "test@rotofrank.com");

            // Assert
            result.PrototypeType.Should().Be(PrototypeType.Concept);
        }

        [Fact]
        public async Task UpdatePrototypeOrderAsync_ShouldMapAllFieldsCorrectly()
        {
            // Arrange
            var entity = new PrototypeOrder { Id = 1 };
            var dto = new UpdatePrototypeOrderDto
            {
                Name = "Updated Name",
                ProductId = "PRD-001",
                PrototypePurpose = "Testing",
                PrototypeDescription = "Description",
                OrderedBy = "Customer X",
                PrototypeType = "Functional",
                AdditionalInfo = "Some info"
            };

            // Act
            await _sut.UpdatePrototypeOrderAsync(entity, dto, false);

            // Assert
            entity.Name.Should().Be(dto.Name);
            entity.ProductId.Should().Be(dto.ProductId);
            entity.PrototypeType.Should().Be(PrototypeType.Functional);
            entity.OrderedBy.Should().Be(dto.OrderedBy);
            entity.AdditionalInfo.Should().Be(dto.AdditionalInfo);
        }

        [Fact]
        public void RemovePrototypeOrder_ShouldCallDbSetRemove()
        {
            // Arrange
            var entity = new PrototypeOrder { Id = 99 };
            var mockSet = new Mock<DbSet<PrototypeOrder>>();
            _dbMock.Setup(x => x.PrototypeOrders).Returns(mockSet.Object);

            // Act
            _sut.RemovePrototypeOrder(entity);

            // Assert
            mockSet.Verify(x => x.Remove(It.Is<PrototypeOrder>(e => e.Id == 99)), Times.Once);
        }

        [Theory]
        [InlineData("owner@test.com", "owner@test.com", false, true)]  // Właściciel
        [InlineData("owner@test.com", "other@test.com", true, true)]   // Admin, nie właściciel
        [InlineData("owner@test.com", "other@test.com", false, false)] // Nie właściciel, nie admin
        public void CanEditTestOrder_ShouldValidatePermissionsCorrectly(string creatorEmail, string loggedUserEmail, bool isAdmin, bool expectedResult)
        {
            // Arrange
            var entity = new PrototypeOrder { CreatorEmail = creatorEmail };

            // Act
            var result = _sut.CanEditTestOrder(entity, loggedUserEmail, isAdmin);

            // Assert
            result.Should().Be(expectedResult);
        }

        [Fact]
        public async Task UpdatePrototypeOrderAsync_ShouldNotChangeType_WhenTypeStringIsInvalid()
        {
            // Arrange
            var entity = new PrototypeOrder { PrototypeType = PrototypeType.Functional };
            var dto = new UpdatePrototypeOrderDto
            {
                PrototypeType = "InvalidType" // Nie sparsuje się
            };

            // Act
            await _sut.UpdatePrototypeOrderAsync(entity, dto, false);

            // Assert
            entity.PrototypeType.Should().Be(PrototypeType.Functional); // Zostaje stara wartość
        }
    }
}