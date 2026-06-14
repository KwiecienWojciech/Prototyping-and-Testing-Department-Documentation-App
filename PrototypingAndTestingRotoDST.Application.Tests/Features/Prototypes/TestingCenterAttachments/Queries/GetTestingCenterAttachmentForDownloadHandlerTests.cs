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
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.TestingCenterAttachments.Queries;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.TestingCenterAttachments.Queries
{
    public class GetTestingCenterAttachmentForDownloadHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldReturnVm_WhenEntityExists()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var existing = new TestingCenterAttachment
            {
                Id = 10,
                FileName = "file.pdf",
                BlobUri = "https://blob/file.pdf"
            };

            var data = new List<TestingCenterAttachment> { existing }.AsQueryable();
            var setMock = CreateAsyncMockDbSet(data);

            context.SetupGet(x => x.TestingCenterAttachments).Returns(setMock.Object);

            var handler = new GetTestingCenterAttachmentForDownloadHandler(context.Object);
            var query = new GetTestingCenterAttachmentForDownloadQuery { Id = existing.Id };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result!.FileName.Should().Be(existing.FileName);
            result.BlobUri.Should().Be(existing.BlobUri);

            context.VerifyGet(x => x.TestingCenterAttachments, Times.AtLeastOnce());
        }

        [Fact]
        public async Task Handle_ShouldReturnNull_WhenEntityDoesNotExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var data = new List<TestingCenterAttachment>().AsQueryable();
            var setMock = CreateAsyncMockDbSet(data);

            context.SetupGet(x => x.TestingCenterAttachments).Returns(setMock.Object);

            var handler = new GetTestingCenterAttachmentForDownloadHandler(context.Object);
            var query = new GetTestingCenterAttachmentForDownloadQuery { Id = 999 };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeNull();

            context.VerifyGet(x => x.TestingCenterAttachments, Times.AtLeastOnce());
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

            public TestAsyncEnumerator(IEnumerator<T> inner)
            {
                _inner = inner;
            }

            public T Current => _inner.Current;

            public ValueTask DisposeAsync()
            {
                _inner.Dispose();
                return ValueTask.CompletedTask;
            }

            public ValueTask<bool> MoveNextAsync()
                => new ValueTask<bool>(_inner.MoveNext());
        }

        private sealed class TestAsyncQueryProvider<TEntity> : IAsyncQueryProvider
        {
            private readonly IQueryProvider _inner;

            public TestAsyncQueryProvider(IQueryProvider inner)
            {
                _inner = inner;
            }

            public IQueryable CreateQuery(Expression expression)
                => new TestAsyncEnumerable<TEntity>(expression);

            public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
                => new TestAsyncEnumerable<TElement>(expression);

            public object Execute(Expression expression)
                => _inner.Execute(expression);

            public TResult Execute<TResult>(Expression expression)
                => _inner.Execute<TResult>(expression);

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
