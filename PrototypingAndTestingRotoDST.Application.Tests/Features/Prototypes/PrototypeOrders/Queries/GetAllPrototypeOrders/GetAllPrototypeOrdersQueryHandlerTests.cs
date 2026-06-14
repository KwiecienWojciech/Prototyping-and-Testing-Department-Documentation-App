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
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Queries.GetAllPrototypeOrders;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.PrototypeOrders.Queries.GetAllPrototypeOrders
{
    public class GetAllPrototypeOrdersQueryHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldReturnMappedDtos_WhenEntitiesExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var entities = new List<PrototypeOrder>
            {
                new PrototypeOrder { Id = 1 },
                new PrototypeOrder { Id = 2 }
            };

            var data = entities.AsQueryable();
            var setMock = CreateAsyncMockDbSet(data);

            context.SetupGet(x => x.PrototypeOrders).Returns(setMock.Object);

            var mapped = new List<PrototypeOrderDto>
            {
                new PrototypeOrderDto { Id = 1 },
                new PrototypeOrderDto { Id = 2 }
            };

            mapper
                .Setup(m => m.Map<List<PrototypeOrderDto>>(It.IsAny<List<PrototypeOrder>>()))
                .Returns(mapped);

            var handler = new GetAllPrototypeOrdersQueryHandler(context.Object, mapper.Object);
            var query = new GetAllPrototypeOrdersQuery();

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(mapped);

            context.VerifyGet(x => x.PrototypeOrders, Times.AtLeastOnce());

            mapper.Verify(m => m.Map<List<PrototypeOrderDto>>(It.Is<List<PrototypeOrder>>(l => l.Count == 2)), Times.Once);

            mapper.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenNoEntitiesExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var entities = new List<PrototypeOrder>();
            var data = entities.AsQueryable();
            var setMock = CreateAsyncMockDbSet(data);

            context.SetupGet(x => x.PrototypeOrders).Returns(setMock.Object);

            var mapped = new List<PrototypeOrderDto>();

            mapper
                .Setup(m => m.Map<List<PrototypeOrderDto>>(It.IsAny<List<PrototypeOrder>>()))
                .Returns(mapped);

            var handler = new GetAllPrototypeOrdersQueryHandler(context.Object, mapper.Object);
            var query = new GetAllPrototypeOrdersQuery();

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();

            context.VerifyGet(x => x.PrototypeOrders, Times.AtLeastOnce());
            mapper.Verify(m => m.Map<List<PrototypeOrderDto>>(It.Is<List<PrototypeOrder>>(l => l.Count == 0)), Times.Once);

            mapper.VerifyNoOtherCalls();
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
