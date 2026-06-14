using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Queries.GetPrototypeOrderById;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.PrototypeOrders.Queries.GetPrototypeOrderById
{
    public class GetPrototypeOrderByIdQueryHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldReturnMappedDto_WhenEntityExists()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var existing = new PrototypeOrder { Id = 10 };

            var data = new List<PrototypeOrder> { existing }.AsQueryable();

            // IMPORTANT: This DbSet mock supports EF async + strips Include/ThenInclude so LINQ-to-Objects won't crash
            var setMock = CreateAsyncMockDbSetIgnoringIncludes(data);

            context.SetupGet(x => x.PrototypeOrders).Returns(setMock.Object);

            var mapped = new PrototypeOrderDetailsDto
            {
                Id = existing.Id
            };

            mapper
                .Setup(m => m.Map<PrototypeOrderDetailsDto>(existing))
                .Returns(mapped);

            var handler = new GetPrototypeOrderByIdQueryHandler(context.Object, mapper.Object);
            var query = new GetPrototypeOrderByIdQuery(existing.Id);

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(mapped);

            context.VerifyGet(x => x.PrototypeOrders, Times.AtLeastOnce());
            mapper.Verify(m => m.Map<PrototypeOrderDetailsDto>(existing), Times.Once);

            mapper.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldMapNull_WhenEntityDoesNotExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var data = new List<PrototypeOrder>().AsQueryable();
            var setMock = CreateAsyncMockDbSetIgnoringIncludes(data);

            context.SetupGet(x => x.PrototypeOrders).Returns(setMock.Object);

            // Handler calls mapper.Map<PrototypeOrderDetailsDto>(entity) even if entity is null
            mapper
                .Setup(m => m.Map<PrototypeOrderDetailsDto>((PrototypeOrder)null!))
                .Returns((PrototypeOrderDetailsDto)null!);

            var handler = new GetPrototypeOrderByIdQueryHandler(context.Object, mapper.Object);
            var query = new GetPrototypeOrderByIdQuery(999);

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeNull();

            context.VerifyGet(x => x.PrototypeOrders, Times.AtLeastOnce());
            mapper.Verify(m => m.Map<PrototypeOrderDetailsDto>((PrototypeOrder)null!), Times.Once);

            mapper.VerifyNoOtherCalls();
        }

        // ==========================================================
        // Async EF Core DbSet Mock that ignores Include/ThenInclude
        // ==========================================================
        private static Mock<DbSet<T>> CreateAsyncMockDbSetIgnoringIncludes<T>(IQueryable<T> data) where T : class
        {
            var mockSet = new Mock<DbSet<T>>();

            mockSet.As<IAsyncEnumerable<T>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<T>(data.GetEnumerator()));

            mockSet.As<IQueryable<T>>()
                .Setup(m => m.Provider)
                .Returns(new IncludeIgnoringAsyncQueryProvider<T>(data.Provider));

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

        /// <summary>
        /// Async query provider that strips Include/ThenInclude calls from expression trees
        /// so LINQ-to-Objects providers can execute the query.
        /// </summary>
        private sealed class IncludeIgnoringAsyncQueryProvider<TEntity> : IAsyncQueryProvider
        {
            private readonly IQueryProvider _inner;

            public IncludeIgnoringAsyncQueryProvider(IQueryProvider inner)
            {
                _inner = inner;
            }

            public IQueryable CreateQuery(Expression expression)
                => new TestAsyncEnumerable<TEntity>(StripIncludes(expression));

            public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
                => new TestAsyncEnumerable<TElement>(StripIncludes(expression));

            public object Execute(Expression expression)
                => _inner.Execute(StripIncludes(expression));

            public TResult Execute<TResult>(Expression expression)
                => _inner.Execute<TResult>(StripIncludes(expression));

            public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
            {
                var cleaned = StripIncludes(expression);
                var resultType = typeof(TResult);

                // When TResult is Task<T>, execute T then wrap in Task.FromResult(T)
                if (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(Task<>))
                {
                    var tResult = resultType.GetGenericArguments()[0];

                    var executeGeneric = typeof(IQueryProvider)
                        .GetMethods()
                        .Single(m => m.Name == nameof(IQueryProvider.Execute) && m.IsGenericMethod)
                        .MakeGenericMethod(tResult);

                    var executionResult = executeGeneric.Invoke(_inner, new object[] { cleaned });

                    var fromResult = typeof(Task)
                        .GetMethods()
                        .Single(m => m.Name == nameof(Task.FromResult) && m.IsGenericMethod)
                        .MakeGenericMethod(tResult);

                    return (TResult)fromResult.Invoke(null, new[] { executionResult })!;
                }

                return Execute<TResult>(cleaned);
            }

            public IAsyncEnumerable<TResult> ExecuteAsync<TResult>(Expression expression)
                => new TestAsyncEnumerable<TResult>(StripIncludes(expression));

            private static Expression StripIncludes(Expression expression)
                => new IncludeStripperVisitor().Visit(expression)!;

            private sealed class IncludeStripperVisitor : ExpressionVisitor
            {
                protected override Expression VisitMethodCall(MethodCallExpression node)
                {
                    // EF Core uses Include / ThenInclude extension methods.
                    // LINQ-to-Objects cannot execute them, so we remove them from the expression tree.
                    if (node.Method.Name is "Include" or "ThenInclude")
                    {
                        // First argument is the source IQueryable
                        return Visit(node.Arguments[0]);
                    }

                    return base.VisitMethodCall(node);
                }
            }
        }

        private sealed class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
        {
            public TestAsyncEnumerable(IEnumerable<T> enumerable) : base(enumerable) { }
            public TestAsyncEnumerable(Expression expression) : base(expression) { }

            public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
                => new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());

            IQueryProvider IQueryable.Provider => new IncludeIgnoringAsyncQueryProvider<T>(this);
        }
    }
}
