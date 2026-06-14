using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Infrastructure.Identity;
using Xunit;

namespace PrototypingAndTestingRotoDST.Infrastructure.Tests.Services
{
    public class ResponsiblePeopleServiceTests
    {
        [Fact]
        public async Task EnsureResponsiblePeopleExistAsync_ShouldAddMissingResponsiblePeople_AndSaveChanges()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var rpData = new List<ResponsiblePerson>().AsQueryable();
            var rpSet = CreateAsyncMockDbSet(rpData);

            rpSet.Setup(s => s.Add(It.IsAny<ResponsiblePerson>()))
                .Returns((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<ResponsiblePerson>)null!);

            context.SetupGet(x => x.ResponsiblePeople).Returns(rpSet.Object);
            context.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            var userMgr = CreateUserManagerMock();

            var user1 = new ApplicationUser { Id = "U1", Email = "john.doe@rotofrank.com" };
            var user2 = new ApplicationUser { Id = "U2", Email = "anna.smith@rotofrank.com" };

            userMgr.Setup(m => m.FindByIdAsync("U1")).ReturnsAsync(user1);
            userMgr.Setup(m => m.FindByIdAsync("U2")).ReturnsAsync(user2);

            var sut = new ResponsiblePeopleService(context.Object, userMgr.Object);

            // Act
            await sut.EnsureResponsiblePeopleExistAsync(new[] { "U1", "U2", "U1" }, CancellationToken.None);

            // Assert
            rpSet.Verify(s => s.Add(It.Is<ResponsiblePerson>(rp =>
                rp.UserId == "U1" &&
                rp.Email == "john.doe@rotofrank.com" &&
                rp.FullName == "John Doe"
            )), Times.Once);

            rpSet.Verify(s => s.Add(It.Is<ResponsiblePerson>(rp =>
                rp.UserId == "U2" &&
                rp.Email == "anna.smith@rotofrank.com" &&
                rp.FullName == "Anna Smith"
            )), Times.Once);

            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            userMgr.Verify(m => m.FindByIdAsync("U1"), Times.Once);
            userMgr.Verify(m => m.FindByIdAsync("U2"), Times.Once);
        }

        [Fact]
        public async Task EnsureResponsiblePeopleExistAsync_ShouldNotAdd_WhenResponsiblePersonAlreadyExists()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var existing = new ResponsiblePerson
            {
                Id = 1,
                UserId = "U1",
                Email = "john.doe@rotofrank.com",
                FullName = "John Doe"
            };

            var rpData = new List<ResponsiblePerson> { existing }.AsQueryable();
            var rpSet = CreateAsyncMockDbSet(rpData);

            context.SetupGet(x => x.ResponsiblePeople).Returns(rpSet.Object);
            context.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            var userMgr = CreateUserManagerMock();
            var sut = new ResponsiblePeopleService(context.Object, userMgr.Object);

            // Act
            await sut.EnsureResponsiblePeopleExistAsync(new[] { "U1" }, CancellationToken.None);

            // Assert
            rpSet.Verify(s => s.Add(It.IsAny<ResponsiblePerson>()), Times.Never);
            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            userMgr.Verify(m => m.FindByIdAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task EnsureResponsiblePeopleExistAsync_ShouldSkip_WhenUserNotFound()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var rpData = new List<ResponsiblePerson>().AsQueryable();
            var rpSet = CreateAsyncMockDbSet(rpData);

            rpSet.Setup(s => s.Add(It.IsAny<ResponsiblePerson>()))
                .Returns((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<ResponsiblePerson>)null!);

            context.SetupGet(x => x.ResponsiblePeople).Returns(rpSet.Object);
            context.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            var userMgr = CreateUserManagerMock();
            userMgr.Setup(m => m.FindByIdAsync("U404")).ReturnsAsync((ApplicationUser?)null);

            var sut = new ResponsiblePeopleService(context.Object, userMgr.Object);

            // Act
            await sut.EnsureResponsiblePeopleExistAsync(new[] { "U404" }, CancellationToken.None);

            // Assert
            rpSet.Verify(s => s.Add(It.IsAny<ResponsiblePerson>()), Times.Never);
            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            userMgr.Verify(m => m.FindByIdAsync("U404"), Times.Once);
        }

        [Fact]
        public async Task UpdateResponsiblePeopleForTestOrderAsync_ShouldCallEnsure_AndSaveChanges()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            // ResponsiblePeople already exist -> Ensure will just SaveChanges once
            var rp1 = new ResponsiblePerson { Id = 10, UserId = "U1", Email = "john.doe@rotofrank.com", FullName = "John Doe" };
            var rpData = new List<ResponsiblePerson> { rp1 }.AsQueryable();
            var rpSet = CreateAsyncMockDbSet(rpData);

            context.SetupGet(x => x.ResponsiblePeople).Returns(rpSet.Object);

            // SaveChanges:
            // 1) EnsureResponsiblePeopleExistAsync
            // 2) UpdateResponsiblePeopleForTestOrderAsync (explicit SaveChanges at end)
            context.SetupSequence(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1)
                .ReturnsAsync(1);

            var userMgr = CreateUserManagerMock();
            var sut = new ResponsiblePeopleService(context.Object, userMgr.Object);

            // Act
            await sut.UpdateResponsiblePeopleForTestOrderAsync(
                testOrderId: 99,
                userIds: new List<string> { "U1", "U1" },
                cancellationToken: CancellationToken.None);

            // Assert
            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
            userMgr.Verify(m => m.FindByIdAsync(It.IsAny<string>()), Times.Never);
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

        // =========================
        // Async EF Core DbSet Mock
        // =========================
        private static Mock<DbSet<T>> CreateAsyncMockDbSet<T>(IQueryable<T> data) where T : class
        {
            var mockSet = new Mock<DbSet<T>>();

            mockSet.As<IAsyncEnumerable<T>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<T>(data.GetEnumerator()));

            mockSet.As<IQueryable<T>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<T>(data.Provider));

            mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(data.Expression);
            mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(data.ElementType);
            mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(() => data.GetEnumerator());

            return mockSet;
        }

        private sealed class TestAsyncEnumerator<T> : IAsyncEnumerator<T>
        {
            private readonly IEnumerator<T> _inner;
            public TestAsyncEnumerator(IEnumerator<T> inner) => _inner = inner;
            public T Current => _inner.Current;

            public ValueTask DisposeAsync()
            {
                _inner.Dispose();
                return ValueTask.CompletedTask;
            }

            public ValueTask<bool> MoveNextAsync() => new ValueTask<bool>(_inner.MoveNext());
        }

        private sealed class TestAsyncQueryProvider<TEntity> : IAsyncQueryProvider
        {
            private readonly IQueryProvider _inner;
            public TestAsyncQueryProvider(IQueryProvider inner) => _inner = inner;

            public IQueryable CreateQuery(Expression expression) => new TestAsyncEnumerable<TEntity>(expression);
            public IQueryable<TElement> CreateQuery<TElement>(Expression expression) => new TestAsyncEnumerable<TElement>(expression);

            public object Execute(Expression expression) => _inner.Execute(expression);
            public TResult Execute<TResult>(Expression expression) => _inner.Execute<TResult>(expression);

            public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
            {
                var resultType = typeof(TResult);

                if (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(Task<>))
                {
                    var tResult = resultType.GetGenericArguments()[0];

                    var executeGeneric = typeof(IQueryProvider)
                        .GetMethods()
                        .Single(m => m.Name == nameof(IQueryProvider.Execute) && m.IsGenericMethod)
                        .MakeGenericMethod(tResult);

                    var executionResult = executeGeneric.Invoke(_inner, new object[] { expression });

                    var fromResult = typeof(Task)
                        .GetMethods()
                        .Single(m => m.Name == nameof(Task.FromResult) && m.IsGenericMethod)
                        .MakeGenericMethod(tResult);

                    return (TResult)fromResult.Invoke(null, new[] { executionResult })!;
                }

                return Execute<TResult>(expression);
            }

            public IAsyncEnumerable<TResult> ExecuteAsync<TResult>(Expression expression)
                => new TestAsyncEnumerable<TResult>(expression);
        }

        private sealed class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
        {
            public TestAsyncEnumerable(IEnumerable<T> enumerable) : base(enumerable) { }
            public TestAsyncEnumerable(Expression expression) : base(expression) { }

            public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
                => new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());

            IQueryProvider IQueryable.Provider => new TestAsyncQueryProvider<T>(this);
        }
    }
}
