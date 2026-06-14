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
    public class OwnerServiceTests
    {
        [Fact]
        public async Task EnsureOwnersExistAsync_ShouldAddMissingOwners_AndSaveChanges()
        {
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var ownersData = new List<Owner>().AsQueryable();
            var ownersSet = CreateAsyncMockDbSet(ownersData);
            ownersSet.Setup(s => s.Add(It.IsAny<Owner>()))
                .Returns((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Owner>)null!);

            context.SetupGet(x => x.Owners).Returns(ownersSet.Object);
            context.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            var userMgr = CreateUserManagerMock();

            var user1 = new ApplicationUser { Id = "U1", Email = "john.doe@rotofrank.com" };
            var user2 = new ApplicationUser { Id = "U2", Email = "anna.smith@rotofrank.com" };

            userMgr.Setup(m => m.FindByIdAsync("U1")).ReturnsAsync(user1);
            userMgr.Setup(m => m.FindByIdAsync("U2")).ReturnsAsync(user2);

            var sut = new OwnerService(context.Object, userMgr.Object);

            await sut.EnsureOwnersExistAsync(new[] { "U1", "U2", "U1" }, CancellationToken.None);

            ownersSet.Verify(s => s.Add(It.Is<Owner>(o =>
                o.UserId == "U1" &&
                o.Email == "john.doe@rotofrank.com" &&
                o.FullName == "John Doe"
            )), Times.Once);

            ownersSet.Verify(s => s.Add(It.Is<Owner>(o =>
                o.UserId == "U2" &&
                o.Email == "anna.smith@rotofrank.com" &&
                o.FullName == "Anna Smith"
            )), Times.Once);

            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            userMgr.Verify(m => m.FindByIdAsync("U1"), Times.Once);
            userMgr.Verify(m => m.FindByIdAsync("U2"), Times.Once);

            // IMPORTANT: do NOT VerifyNoOtherCalls on UserManager because it does internal property sets (Logger etc.)
        }

        [Fact]
        public async Task EnsureOwnersExistAsync_ShouldNotAdd_WhenOwnerAlreadyExists()
        {
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var existingOwner = new Owner { Id = 1, UserId = "U1", Email = "john.doe@rotofrank.com", FullName = "John Doe" };
            var ownersData = new List<Owner> { existingOwner }.AsQueryable();
            var ownersSet = CreateAsyncMockDbSet(ownersData);

            context.SetupGet(x => x.Owners).Returns(ownersSet.Object);
            context.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            var userMgr = CreateUserManagerMock();
            var sut = new OwnerService(context.Object, userMgr.Object);

            await sut.EnsureOwnersExistAsync(new[] { "U1" }, CancellationToken.None);

            ownersSet.Verify(s => s.Add(It.IsAny<Owner>()), Times.Never);
            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            userMgr.Verify(m => m.FindByIdAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task EnsureOwnersExistAsync_ShouldSkip_WhenUserNotFound()
        {
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var ownersData = new List<Owner>().AsQueryable();
            var ownersSet = CreateAsyncMockDbSet(ownersData);
            ownersSet.Setup(s => s.Add(It.IsAny<Owner>()))
                .Returns((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Owner>)null!);

            context.SetupGet(x => x.Owners).Returns(ownersSet.Object);
            context.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            var userMgr = CreateUserManagerMock();
            userMgr.Setup(m => m.FindByIdAsync("U404")).ReturnsAsync((ApplicationUser?)null);

            var sut = new OwnerService(context.Object, userMgr.Object);

            await sut.EnsureOwnersExistAsync(new[] { "U404" }, CancellationToken.None);

            ownersSet.Verify(s => s.Add(It.IsAny<Owner>()), Times.Never);
            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            userMgr.Verify(m => m.FindByIdAsync("U404"), Times.Once);
        }

        [Fact]
        public async Task UpdateOwnersForTestOrderAsync_ShouldRemoveExistingLinks_AndAddNewLinks_AndSaveChanges()
        {
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var userMgr = CreateUserManagerMock();

            var owner1 = new Owner { Id = 10, UserId = "U1", Email = "john.doe@rotofrank.com", FullName = "John Doe" };
            var owner2 = new Owner { Id = 20, UserId = "U2", Email = "anna.smith@rotofrank.com", FullName = "Anna Smith" };

            var ownersData = new List<Owner> { owner1, owner2 }.AsQueryable();
            var ownersSet = CreateAsyncMockDbSet(ownersData);
            context.SetupGet(x => x.Owners).Returns(ownersSet.Object);

            var existingLinks = new List<TestOrderOwner>
            {
                new TestOrderOwner { TestOrderId = 99, OwnerId = 10 },
                new TestOrderOwner { TestOrderId = 99, OwnerId = 999 }
            };
            var linksData = existingLinks.AsQueryable();
            var linksSet = CreateAsyncMockDbSet(linksData);

            linksSet.Setup(s => s.RemoveRange(It.IsAny<IEnumerable<TestOrderOwner>>()));
            linksSet.Setup(s => s.Add(It.IsAny<TestOrderOwner>()))
                .Returns((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<TestOrderOwner>)null!);

            context.SetupGet(x => x.TestOrderOwners).Returns(linksSet.Object);

            context.SetupSequence(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1) // EnsureOwnersExistAsync
                .ReturnsAsync(1); // UpdateOwnersForTestOrderAsync

            var sut = new OwnerService(context.Object, userMgr.Object);

            await sut.UpdateOwnersForTestOrderAsync(99, new List<string> { "U1", "U2", "U2" }, CancellationToken.None);

            linksSet.Verify(s => s.RemoveRange(It.Is<IEnumerable<TestOrderOwner>>(lst => lst.Count() == 2)), Times.Once);
            linksSet.Verify(s => s.Add(It.Is<TestOrderOwner>(x => x.TestOrderId == 99 && x.OwnerId == 10)), Times.Once);
            linksSet.Verify(s => s.Add(It.Is<TestOrderOwner>(x => x.TestOrderId == 99 && x.OwnerId == 20)), Times.Once);

            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
            userMgr.Verify(m => m.FindByIdAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task AssignOwnerToTestOrderAsync_ShouldCreateOwner_WhenNotExists_ThenCreateLink_WhenNotExists()
        {
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var userMgr = CreateUserManagerMock();

            var ownersData = new List<Owner>().AsQueryable();
            var ownersSet = CreateAsyncMockDbSet(ownersData);
            ownersSet.Setup(s => s.Add(It.IsAny<Owner>()))
                .Returns((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Owner>)null!);

            context.SetupGet(x => x.Owners).Returns(ownersSet.Object);

            var linksData = new List<TestOrderOwner>().AsQueryable();
            var linksSet = CreateAsyncMockDbSet(linksData);
            linksSet.Setup(s => s.Add(It.IsAny<TestOrderOwner>()))
                .Returns((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<TestOrderOwner>)null!);

            context.SetupGet(x => x.TestOrderOwners).Returns(linksSet.Object);

            userMgr.Setup(m => m.FindByEmailAsync("john.doe@rotofrank.com"))
                .ReturnsAsync(new ApplicationUser { Id = "U1", Email = "john.doe@rotofrank.com" });

            context.SetupSequence(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1) // after creating owner
                .ReturnsAsync(1); // after creating link

            var sut = new OwnerService(context.Object, userMgr.Object);

            await sut.AssignOwnerToTestOrderAsync(99, "john.doe@rotofrank.com", CancellationToken.None);

            ownersSet.Verify(s => s.Add(It.Is<Owner>(o =>
                o.Email == "john.doe@rotofrank.com" &&
                o.FullName == "John Doe" &&
                o.UserId == "U1"
            )), Times.Once);

            linksSet.Verify(s => s.Add(It.Is<TestOrderOwner>(x => x.TestOrderId == 99)), Times.Once);

            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
            userMgr.Verify(m => m.FindByEmailAsync("john.doe@rotofrank.com"), Times.Once);
        }

        // -------------------------
        // Helpers: UserManager mock
        // -------------------------
        private static Mock<UserManager<ApplicationUser>> CreateUserManagerMock()
        {
            var store = new Mock<IUserStore<ApplicationUser>>();

            // Provide required dependencies to avoid internal setter calls being tracked weirdly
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
