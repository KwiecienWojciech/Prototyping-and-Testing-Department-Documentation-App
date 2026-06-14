using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using FluentAssertions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Exceptions;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Commands.UpdatePrototypeOrder;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.PrototypeOrders.Commands.UpdatePrototypeOrder
{
    public class UpdatePrototypeOrderCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldUpdatePrototype_SaveChanges_WhenPrototypeExists_AndSelectedTestOrderIdsIsNull()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);
            var service = new Mock<IPrototypeOrdersService>(MockBehavior.Strict);

            var existingPrototype = new PrototypeOrder
            {
                Id = 10
            };

            var prototypeOrdersData = new List<PrototypeOrder> { existingPrototype }.AsQueryable();
            var prototypeOrdersSetMock = CreateAsyncMockDbSet(prototypeOrdersData);

            // TestOrders: can be empty; handler still queries them (with empty list) -> returns empty
            var testOrdersData = new List<TestOrder>().AsQueryable();
            var testOrdersSetMock = CreateAsyncMockDbSet(testOrdersData);

            context.SetupGet(x => x.PrototypeOrders).Returns(prototypeOrdersSetMock.Object);
            context.SetupGet(x => x.TestOrders).Returns(testOrdersSetMock.Object);

            var dto = new UpdatePrototypeOrderDto
            {
                Id = existingPrototype.Id,
                Name = "Updated name",
                SelectedTestOrderIds = null // important case: handler should treat as empty list
            };

            var command = new UpdatePrototypeOrderCommand(dto, loggedUserEmail: "user@company.com", isAdmin: false);

            service
                .Setup(s => s.UpdatePrototypeOrderAsync(existingPrototype, dto, false))
                .Returns(Task.CompletedTask);

            context
                .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var handler = new UpdatePrototypeOrderCommandHandler(context.Object, mapper.Object, service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            // DbSet properties may be accessed more than once (query pipeline etc.)
            context.VerifyGet(x => x.PrototypeOrders, Times.AtLeastOnce());
            context.VerifyGet(x => x.TestOrders, Times.AtLeastOnce());

            service.Verify(s => s.UpdatePrototypeOrderAsync(existingPrototype, dto, false), Times.Once);
            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            // Mapper is not used in handler right now
            mapper.VerifyNoOtherCalls();
            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldQueryTestOrders_BySelectedIds_Update_AndSaveChanges_WhenPrototypeExists()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);
            var service = new Mock<IPrototypeOrdersService>(MockBehavior.Strict);

            var existingPrototype = new PrototypeOrder { Id = 10 };

            var prototypeOrdersData = new List<PrototypeOrder> { existingPrototype }.AsQueryable();
            var prototypeOrdersSetMock = CreateAsyncMockDbSet(prototypeOrdersData);

            // Two test orders in "DB"
            var t1 = new TestOrder { Id = 1 };
            var t2 = new TestOrder { Id = 2 };
            var t3 = new TestOrder { Id = 3 }; // not selected
            var testOrdersData = new List<TestOrder> { t1, t2, t3 }.AsQueryable();
            var testOrdersSetMock = CreateAsyncMockDbSet(testOrdersData);

            context.SetupGet(x => x.PrototypeOrders).Returns(prototypeOrdersSetMock.Object);
            context.SetupGet(x => x.TestOrders).Returns(testOrdersSetMock.Object);

            var dto = new UpdatePrototypeOrderDto
            {
                Id = existingPrototype.Id,
                Name = "Updated name",
                SelectedTestOrderIds = new List<int> { 1, 2 }
            };

            var command = new UpdatePrototypeOrderCommand(dto, loggedUserEmail: "user@company.com", isAdmin: true);

            service
                .Setup(s => s.UpdatePrototypeOrderAsync(existingPrototype, dto, true))
                .Returns(Task.CompletedTask);

            context
                .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var handler = new UpdatePrototypeOrderCommandHandler(context.Object, mapper.Object, service.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);

            context.VerifyGet(x => x.PrototypeOrders, Times.AtLeastOnce());
            context.VerifyGet(x => x.TestOrders, Times.AtLeastOnce());

            service.Verify(s => s.UpdatePrototypeOrderAsync(existingPrototype, dto, true), Times.Once);
            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            mapper.VerifyNoOtherCalls();
            service.VerifyNoOtherCalls();

            // NOTE:
            // We do not directly assert what was returned from ToListAsync (handler doesn't use it),
            // but this test guarantees ToListAsync can run (async provider is in place) and flow completes.
        }

        [Fact]
        public async Task Handle_ShouldThrowNotFoundException_WhenPrototypeDoesNotExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);
            var service = new Mock<IPrototypeOrdersService>(MockBehavior.Strict);

            var prototypeOrdersData = new List<PrototypeOrder>().AsQueryable();
            var prototypeOrdersSetMock = CreateAsyncMockDbSet(prototypeOrdersData);

            // TestOrders won't be reached if prototype is not found, but setup safe anyway
            var testOrdersData = new List<TestOrder>().AsQueryable();
            var testOrdersSetMock = CreateAsyncMockDbSet(testOrdersData);

            context.SetupGet(x => x.PrototypeOrders).Returns(prototypeOrdersSetMock.Object);
            context.SetupGet(x => x.TestOrders).Returns(testOrdersSetMock.Object);

            var dto = new UpdatePrototypeOrderDto
            {
                Id = 999,
                Name = "Does not matter",
                SelectedTestOrderIds = new List<int> { 1, 2 }
            };

            var command = new UpdatePrototypeOrderCommand(dto, loggedUserEmail: "user@company.com", isAdmin: false);

            var handler = new UpdatePrototypeOrderCommandHandler(context.Object, mapper.Object, service.Object);

            // Act
            var act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>();

            service.Verify(
                s => s.UpdatePrototypeOrderAsync(It.IsAny<PrototypeOrder>(), It.IsAny<UpdatePrototypeOrderDto>(), It.IsAny<bool>()),
                Times.Never);

            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);

            // DbSet for PrototypeOrders is accessed (query)
            context.VerifyGet(x => x.PrototypeOrders, Times.AtLeastOnce());

            mapper.VerifyNoOtherCalls();
            service.VerifyNoOtherCalls();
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
