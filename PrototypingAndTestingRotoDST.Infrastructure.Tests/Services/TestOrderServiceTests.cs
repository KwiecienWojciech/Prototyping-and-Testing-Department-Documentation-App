using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Domain.Enums;
using PrototypingAndTestingRotoDST.Infrastructure.Identity;
using PrototypingAndTestingRotoDST.Infrastructure.Services;
using Xunit;

namespace PrototypingAndTestingRotoDST.Infrastructure.Tests.Services
{
    public class TestOrderServiceTests
    {
        [Fact]
        public void CreateTestOrder_ShouldSetCreatorName_WhenRotoEmailHasTwoParts()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var userMgr = CreateUserManagerMock();
            var sut = new TestOrderService(context.Object, userMgr.Object);

            var dto = new CreateTestOrderDto
            {
                Name = "T1",
                ProjectId = 10,
                Description = "Desc",
                EstimatedEndDate = new DateTime(2026, 1, 31)
            };

            // Act
            var entity = sut.CreateTestOrder(dto, "john.doe@rotofrank.com");

            // Assert
            entity.Name.Should().Be(dto.Name);
            entity.ProjectId.Should().Be(dto.ProjectId);
            entity.Description.Should().Be(dto.Description);
            entity.EstimatedEndDate.Should().Be(dto.EstimatedEndDate);

            entity.CreatorEmail.Should().Be("john.doe@rotofrank.com");
            entity.CreatorName.Should().Be("John Doe");

            entity.Priority.Should().Be(Priority.Low);
            entity.TestOrderStatus.Should().Be(TestOrderStatus.Waiting);
        }

        [Fact]
        public void CreateTestOrder_ShouldKeepCreatorNameNull_WhenEmailIsNull()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var userMgr = CreateUserManagerMock();
            var sut = new TestOrderService(context.Object, userMgr.Object);

            var dto = new CreateTestOrderDto
            {
                Name = "T1",
                ProjectId = 10,
                Description = "Desc",
                EstimatedEndDate = new DateTime(2026, 1, 31)
            };

            // Act
            var entity = sut.CreateTestOrder(dto, null);

            // Assert
            entity.CreatorEmail.Should().BeNull();
            entity.CreatorName.Should().BeNull();
        }

        [Fact]
        public void CreateTestOrder_ShouldKeepCreatorNameNull_WhenEmailIsNotRotoDomain()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var userMgr = CreateUserManagerMock();
            var sut = new TestOrderService(context.Object, userMgr.Object);

            var dto = new CreateTestOrderDto
            {
                Name = "T1",
                ProjectId = 10,
                Description = "Desc",
                EstimatedEndDate = new DateTime(2026, 1, 31)
            };

            // Act
            var entity = sut.CreateTestOrder(dto, "john.doe@gmail.com");

            // Assert
            entity.CreatorEmail.Should().Be("john.doe@gmail.com");
            entity.CreatorName.Should().BeNull();
        }

        [Fact]
        public async Task UpdateTestOrderAsync_ShouldUpdateCreatorFromIdentity_WhenSelectedCreatorIdProvided()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var userMgr = CreateUserManagerMock();

            userMgr.Setup(m => m.FindByIdAsync("U1"))
                .ReturnsAsync(new ApplicationUser { Id = "U1", Email = "anna.smith@rotofrank.com" });

            var sut = new TestOrderService(context.Object, userMgr.Object);

            var entity = new TestOrder
            {
                Name = "Old",
                Description = "Old",
                ProjectId = 1,
                EstimatedEndDate = new DateTime(2026, 1, 1),
                CreatorEmail = "old@rotofrank.com",
                CreatorName = "Old Name",
                Priority = Priority.Low,
                TestOrderStatus = TestOrderStatus.Waiting
            };

            var dto = new UpdateTestOrderDto
            {
                Name = "New",
                Description = "New Desc",
                ProjectId = 2,
                EstimatedEndDate = new DateTime(2026, 2, 2),

                SelectedCreatorId = "U1",

                Priority = "High",
                TestOrderStatus = "Finished"
            };

            // Act
            await sut.UpdateTestOrderAsync(entity, dto, isAdmin: false);

            // Assert
            entity.Name.Should().Be(dto.Name);
            entity.Description.Should().Be(dto.Description);
            entity.ProjectId.Should().Be(dto.ProjectId);
            entity.EstimatedEndDate.Should().Be(dto.EstimatedEndDate);

            entity.CreatorEmail.Should().Be("anna.smith@rotofrank.com");
            entity.CreatorName.Should().Be("Anna Smith");

            entity.Priority.Should().Be(Priority.High);
            entity.TestOrderStatus.Should().Be(TestOrderStatus.Finished);

            userMgr.Verify(m => m.FindByIdAsync("U1"), Times.Once);
        }

        [Fact]
        public async Task UpdateTestOrderAsync_ShouldUseDtoCreator_WhenSelectedCreatorIdIsEmpty()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var userMgr = CreateUserManagerMock();
            var sut = new TestOrderService(context.Object, userMgr.Object);

            var entity = new TestOrder
            {
                CreatorEmail = "old@rotofrank.com",
                CreatorName = "Old Name",
                Priority = Priority.Low,
                TestOrderStatus = TestOrderStatus.Waiting
            };

            var dto = new UpdateTestOrderDto
            {
                Name = "New",
                Description = "New Desc",
                ProjectId = 2,
                EstimatedEndDate = new DateTime(2026, 2, 2),

                SelectedCreatorId = null,
                CreatorEmail = "x@x.com",
                CreatorName = "X",

                Priority = "Medium",
                TestOrderStatus = "Waiting"
            };

            // Act
            await sut.UpdateTestOrderAsync(entity, dto, isAdmin: false);

            // Assert
            entity.CreatorEmail.Should().Be("x@x.com");
            entity.CreatorName.Should().Be("X");

            userMgr.Verify(m => m.FindByIdAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task UpdateTestOrderAsync_ShouldSetPriorityNull_WhenPriorityIsInvalid()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var userMgr = CreateUserManagerMock();
            var sut = new TestOrderService(context.Object, userMgr.Object);

            var entity = new TestOrder { Priority = Priority.Low, TestOrderStatus = TestOrderStatus.Waiting };

            var dto = new UpdateTestOrderDto
            {
                Name = "N",
                Description = "D",
                ProjectId = 1,
                EstimatedEndDate = new DateTime(2026, 2, 2),
                SelectedCreatorId = null,
                CreatorEmail = "x@x.com",
                CreatorName = "X",
                Priority = "NOT_A_REAL_PRIORITY",
                TestOrderStatus = "Waiting"
            };

            // Act
            await sut.UpdateTestOrderAsync(entity, dto, isAdmin: false);

            // Assert
            entity.Priority.Should().BeNull();
            entity.TestOrderStatus.Should().Be(TestOrderStatus.Waiting);
        }

        [Fact]
        public async Task UpdateTestOrderAsync_ShouldNotChangeStatus_WhenStatusIsInvalid()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var userMgr = CreateUserManagerMock();
            var sut = new TestOrderService(context.Object, userMgr.Object);

            var entity = new TestOrder { TestOrderStatus = TestOrderStatus.Waiting };

            var dto = new UpdateTestOrderDto
            {
                Name = "N",
                Description = "D",
                ProjectId = 1,
                EstimatedEndDate = new DateTime(2026, 2, 2),
                SelectedCreatorId = null,
                CreatorEmail = "x@x.com",
                CreatorName = "X",
                Priority = "Low",
                TestOrderStatus = "NOT_A_STATUS"
            };

            // Act
            await sut.UpdateTestOrderAsync(entity, dto, isAdmin: false);

            // Assert
            entity.TestOrderStatus.Should().Be(TestOrderStatus.Waiting);
        }

        [Theory]
        [InlineData("Waiting", TestOrderStatus.Waiting)]
        [InlineData("waiting", TestOrderStatus.Waiting)]
        [InlineData("FINISHED", TestOrderStatus.Finished)]
        public async Task UpdateTestOrderAsync_ShouldParseStatus_CaseInsensitive(string input, TestOrderStatus expected)
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var userMgr = CreateUserManagerMock();
            var sut = new TestOrderService(context.Object, userMgr.Object);

            var entity = new TestOrder { TestOrderStatus = TestOrderStatus.Waiting };

            var dto = new UpdateTestOrderDto
            {
                Name = "N",
                Description = "D",
                ProjectId = 1,
                EstimatedEndDate = new DateTime(2026, 2, 2),
                SelectedCreatorId = null,
                CreatorEmail = "x@x.com",
                CreatorName = "X",
                Priority = "Low",
                TestOrderStatus = input
            };

            // Act
            await sut.UpdateTestOrderAsync(entity, dto, isAdmin: false);

            // Assert
            entity.TestOrderStatus.Should().Be(expected);
        }

        [Theory]
        [InlineData("john.doe@rotofrank.com", true, false)]
        [InlineData("john.doe@rotofrank.com", false, true)]
        [InlineData("other@rotofrank.com", false, false)]
        public void CanEditTestOrder_ShouldReturnExpected(string loggedEmail, bool isCreator, bool isAdmin)
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var userMgr = CreateUserManagerMock();
            var sut = new TestOrderService(context.Object, userMgr.Object);

            var entity = new TestOrder
            {
                CreatorEmail = isCreator ? loggedEmail : "john.doe@rotofrank.com"
            };

            // Act
            var canEdit = sut.CanEditTestOrder(entity, loggedEmail, isAdmin);

            // Assert
            canEdit.Should().Be(isCreator || isAdmin);
        }

        [Fact]
        public void RemoveTestOrder_ShouldCallDbSetRemove()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var userMgr = CreateUserManagerMock();

            var set = new Mock<DbSet<TestOrder>>(MockBehavior.Strict);
            context.SetupGet(x => x.TestOrders).Returns(set.Object);

            var entity = new TestOrder { Id = 10 };

            set.Setup(s => s.Remove(entity))
               .Returns((EntityEntry<TestOrder>)null!);

            var sut = new TestOrderService(context.Object, userMgr.Object);

            // Act
            sut.RemoveTestOrder(entity);

            // Assert
            set.Verify(s => s.Remove(entity), Times.Once);
        }

        // -------------------------
        // Helpers: UserManager mock
        // -------------------------
        private static Mock<UserManager<ApplicationUser>> CreateUserManagerMock()
        {
            var store = new Mock<IUserStore<ApplicationUser>>();

            var options = new Mock<Microsoft.Extensions.Options.IOptions<IdentityOptions>>();
            options.Setup(o => o.Value).Returns(new IdentityOptions());

            var pwdHasher = new Mock<IPasswordHasher<ApplicationUser>>();
            var userValidators = new List<IUserValidator<ApplicationUser>>();
            var pwdValidators = new List<IPasswordValidator<ApplicationUser>>();
            var normalizer = new Mock<ILookupNormalizer>();
            var errors = new IdentityErrorDescriber();
            var services = new Mock<IServiceProvider>();
            var logger = new Mock<ILogger<UserManager<ApplicationUser>>>();

            return new Mock<UserManager<ApplicationUser>>(
                store.Object,
                options.Object,
                pwdHasher.Object,
                userValidators,
                pwdValidators,
                normalizer.Object,
                errors,
                services.Object,
                logger.Object);
        }
    }
}
