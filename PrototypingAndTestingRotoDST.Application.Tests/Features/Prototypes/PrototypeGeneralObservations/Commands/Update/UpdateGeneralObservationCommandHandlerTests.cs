using System;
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
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Exceptions;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Commands.Update;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.PrototypeGeneralObservations.Commands.Update
{
    public class UpdateGeneralObservationCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldUpdate_SaveChanges_AndReturnMappedDto_WhenEntityExists()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var service = new Mock<IPrototypeGeneralObservationService>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var existing = new PrototypeGeneralObservation
            {
                Id = 10,
                Name = "Old",
                Observation = "Old obs",
                PrototypeOrderId = 99,
                CreatedAt = new DateTime(2026, 1, 21, 10, 0, 0),
                CreatorEmail = "x@x.com",
                CreatorName = "X"
            };

            var data = new List<PrototypeGeneralObservation> { existing }.AsQueryable();
            var setMock = CreateAsyncMockDbSet(data);

            context.SetupGet(x => x.PrototypeGeneralObservations).Returns(setMock.Object);

            var dto = new UpdateGeneralObservationDto
            {
                Id = existing.Id,
                Name = "New name",
                Observation = "New obs"
            };

            var command = new UpdateGeneralObservationCommand
            {
                Dto = dto
            };

            service
                .Setup(s => s.UpdateGeneralObservation(existing, dto));

            context
                .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var mappedDto = new GeneralObservationDto
            {
                Id = existing.Id,
                Name = dto.Name,
                Observation = dto.Observation,
                PrototypeOrderId = existing.PrototypeOrderId,
                CreatedAt = existing.CreatedAt,
                CreatorEmail = existing.CreatorEmail,
                CreatorName = existing.CreatorName
            };

            mapper
                .Setup(m => m.Map<GeneralObservationDto>(existing))
                .Returns(mappedDto);

            var handler = new UpdateGeneralObservationCommandHandler(context.Object, service.Object, mapper.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(mappedDto);

            service.Verify(s => s.UpdateGeneralObservation(existing, dto), Times.Once);
            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            mapper.Verify(m => m.Map<GeneralObservationDto>(existing), Times.Once);

            // IMPORTANT:
            // Do NOT VerifyNoOtherCalls() on context because EF async query touches IQueryable internals.
            service.VerifyNoOtherCalls();
            mapper.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldThrowNotFoundException_WhenEntityDoesNotExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var service = new Mock<IPrototypeGeneralObservationService>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var data = new List<PrototypeGeneralObservation>().AsQueryable();
            var setMock = CreateAsyncMockDbSet(data);

            context.SetupGet(x => x.PrototypeGeneralObservations).Returns(setMock.Object);

            var dto = new UpdateGeneralObservationDto
            {
                Id = 999,
                Name = "New",
                Observation = "New obs"
            };

            var command = new UpdateGeneralObservationCommand
            {
                Dto = dto
            };

            var handler = new UpdateGeneralObservationCommandHandler(context.Object, service.Object, mapper.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>();

            service.Verify(
                s => s.UpdateGeneralObservation(It.IsAny<PrototypeGeneralObservation>(), It.IsAny<UpdateGeneralObservationDto>()),
                Times.Never);

            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);

            mapper.Verify(m => m.Map<GeneralObservationDto>(It.IsAny<PrototypeGeneralObservation>()), Times.Never);

            // Again: do NOT VerifyNoOtherCalls on context
            service.VerifyNoOtherCalls();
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

            // EF calls this for FirstOrDefaultAsync / SingleOrDefaultAsync etc.
            public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
            {
                var resultType = typeof(TResult);

                // When TResult is Task<T>, execute T then wrap in Task.FromResult(T)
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
