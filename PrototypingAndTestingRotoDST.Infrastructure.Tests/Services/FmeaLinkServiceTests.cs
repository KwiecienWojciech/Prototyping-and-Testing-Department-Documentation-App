using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;
using PrototypingAndTestingRotoDST.Infrastructure.Services;
using Xunit;

namespace PrototypingAndTestingRotoDST.Infrastructure.Tests.Services
{
    public class FmeaLinkServiceTests
    {
        [Fact]
        public void Add_ShouldReturnNewEntity_WithProvidedFields()
        {
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var sut = new FmeaLinkService(context.Object);

            var result = sut.Add(fmeaId: 5, url: "https://example.com", description: "desc");

            result.Should().NotBeNull();
            result.FmeaId.Should().Be(5);
            result.Url.Should().Be("https://example.com");
            result.Description.Should().Be("desc");
        }

        [Fact]
        public async Task RemoveAsync_ShouldRemoveEntity_AndSaveChanges_WhenLinkExists()
        {
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var existing = new TestOrderFmeaLink
            {
                Id = 10,
                FmeaId = 5,
                Url = "https://example.com",
                Description = "desc"
            };

            var data = new List<TestOrderFmeaLink> { existing }.AsQueryable();
            var setMock = CreateAsyncMockDbSet(data);

            // Strict-friendly: Remove must return EntityEntry<T> (service ignores it)
            setMock.Setup(s => s.Remove(existing))
                .Returns((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<TestOrderFmeaLink>)null!);

            context.SetupGet(x => x.testOrderFmeaLinks).Returns(setMock.Object);
            context.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            var sut = new FmeaLinkService(context.Object);

            await sut.RemoveAsync(existing.Id, CancellationToken.None);

            setMock.Verify(s => s.Remove(existing), Times.Once);
            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            // EF touches IQueryable.Provider/Expression internally -> do NOT VerifyNoOtherCalls on DbSet
            // and do NOT verify exact number of getter calls
            context.VerifyGet(x => x.testOrderFmeaLinks, Times.AtLeastOnce());
        }

        [Fact]
        public async Task RemoveAsync_ShouldThrowException_AndNotRemoveOrSave_WhenLinkDoesNotExist()
        {
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var data = new List<TestOrderFmeaLink>().AsQueryable();
            var setMock = CreateAsyncMockDbSet(data);

            context.SetupGet(x => x.testOrderFmeaLinks).Returns(setMock.Object);

            var sut = new FmeaLinkService(context.Object);

            Func<Task> act = async () => await sut.RemoveAsync(999, CancellationToken.None);

            await act.Should().ThrowAsync<Exception>()
                .WithMessage("Fmea link not found");

            setMock.Verify(s => s.Remove(It.IsAny<TestOrderFmeaLink>()), Times.Never);
            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);

            context.VerifyGet(x => x.testOrderFmeaLinks, Times.AtLeastOnce());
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
