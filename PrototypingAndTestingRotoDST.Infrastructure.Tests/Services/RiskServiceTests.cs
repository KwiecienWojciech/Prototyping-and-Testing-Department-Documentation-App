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
using PrototypingAndTestingRotoDST.Application.Exceptions;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Commands.Create;
using PrototypingAndTestingRotoDST.Application.Features.Risks.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Infrastructure.Services;
using Xunit;

namespace PrototypingAndTestingRotoDST.Infrastructure.Tests.Services
{
    public class RiskServiceTests
    {
        [Fact]
        public async Task CreateRiskAsync_ShouldAddEntity_SaveChanges_AndReturnMappedDto()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var risksData = new List<Risk>().AsQueryable();
            var risksSet = CreateAsyncMockDbSet(risksData);

            risksSet.Setup(s => s.Add(It.IsAny<Risk>()))
                .Returns((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Risk>)null!);

            context.SetupGet(x => x.Risks).Returns(risksSet.Object);

            context.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var cmd = new CreateRiskCommand
            {
                RiskName = "R1",
                RiskDescription = "Desc",
                CurrentRpn = 100,
                TargetRpn = 50,
                TestOrderId = 123
            };

            // We verify mapping is called with the created entity (properties match cmd)
            var mapped = new RiskDto
            {
                Id = 999,
                RiskName = cmd.RiskName,
                RiskDescription = cmd.RiskDescription,
                CurrentRpn = cmd.CurrentRpn,
                TargetRpn = cmd.TargetRpn,
                TestOrderId = cmd.TestOrderId
            };

            mapper.Setup(m => m.Map<RiskDto>(It.Is<Risk>(r =>
                    r.RiskName == cmd.RiskName &&
                    r.RiskDescription == cmd.RiskDescription &&
                    r.CurrentRpn == cmd.CurrentRpn &&
                    r.TargetRpn == cmd.TargetRpn &&
                    r.TestOrderId == cmd.TestOrderId
                )))
                .Returns(mapped);

            var sut = new RiskService(context.Object, mapper.Object);

            // Act
            var result = await sut.CreateRiskAsync(cmd, CancellationToken.None);

            // Assert
            result.Should().BeEquivalentTo(mapped);

            risksSet.Verify(s => s.Add(It.Is<Risk>(r =>
                r.RiskName == cmd.RiskName &&
                r.RiskDescription == cmd.RiskDescription &&
                r.CurrentRpn == cmd.CurrentRpn &&
                r.TargetRpn == cmd.TargetRpn &&
                r.TestOrderId == cmd.TestOrderId
            )), Times.Once);

            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            mapper.Verify(m => m.Map<RiskDto>(It.IsAny<Risk>()), Times.Once);
        }

        [Fact]
        public async Task DeleteRiskAsync_ShouldRemove_AndSaveChanges_WhenEntityExists()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var existing = new Risk { Id = 10 };

            var risksData = new List<Risk> { existing }.AsQueryable();
            var risksSet = CreateAsyncMockDbSet(risksData);

            context.SetupGet(x => x.Risks).Returns(risksSet.Object);

            // Remove returns EntityEntry<T> in EF Core
            risksSet.Setup(s => s.Remove(existing))
                .Returns((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Risk>)null!);

            context.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var sut = new RiskService(context.Object, mapper.Object);

            // Act
            await sut.DeleteRiskAsync(existing.Id, CancellationToken.None);

            // Assert
            risksSet.Verify(s => s.Remove(existing), Times.Once);
            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            // mapper should not be used here
            mapper.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task DeleteRiskAsync_ShouldNotRemoveOrSave_WhenEntityDoesNotExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var risksData = new List<Risk>().AsQueryable();
            var risksSet = CreateAsyncMockDbSet(risksData);

            context.SetupGet(x => x.Risks).Returns(risksSet.Object);

            var sut = new RiskService(context.Object, mapper.Object);

            // Act
            await sut.DeleteRiskAsync(999, CancellationToken.None);

            // Assert
            risksSet.Verify(s => s.Remove(It.IsAny<Risk>()), Times.Never);
            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            mapper.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task UpdateRiskAsync_ShouldThrowNotFoundException_WhenEntityDoesNotExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            // FindAsync is on DbSet, so we mock Risks to return a DbSet with FindAsync setup
            var risksSet = new Mock<DbSet<Risk>>(MockBehavior.Strict);

            context.SetupGet(x => x.Risks).Returns(risksSet.Object);

            risksSet.Setup(s => s.FindAsync(It.IsAny<object[]>()))
                .Returns(new ValueTask<Risk?>((Risk?)null));

            var sut = new RiskService(context.Object, mapper.Object);

            var dto = new UpdateRiskDto
            {
                Id = 404,
                RiskName = "N",
                RiskDescription = "D",
                CurrentRpn = 10,
                TargetRpn = 5
            };

            // Act
            Func<Task> act = async () => await sut.UpdateRiskAsync(dto);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>();

            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            mapper.Verify(m => m.Map<RiskDto>(It.IsAny<Risk>()), Times.Never);
        }

        [Fact]
        public async Task UpdateRiskAsync_ShouldUpdateFields_SaveChanges_AndReturnMappedDto_WhenEntityExists()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var entity = new Risk
            {
                Id = 10,
                RiskName = "Old",
                RiskDescription = "Old",
                CurrentRpn = 100,
                TargetRpn = 50,
                TestOrderId = 123
            };

            var risksSet = new Mock<DbSet<Risk>>(MockBehavior.Strict);
            context.SetupGet(x => x.Risks).Returns(risksSet.Object);

            risksSet.Setup(s => s.FindAsync(It.Is<object[]>(a => (int)a[0] == 10)))
                .Returns(new ValueTask<Risk?>(entity));

            context.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var dto = new UpdateRiskDto
            {
                Id = 10,
                RiskName = "New",
                RiskDescription = "New Desc",
                CurrentRpn = 20,
                TargetRpn = 5
            };

            var mapped = new RiskDto
            {
                Id = 10,
                RiskName = dto.RiskName,
                RiskDescription = dto.RiskDescription,
                CurrentRpn = dto.CurrentRpn,
                TargetRpn = dto.TargetRpn,
                TestOrderId = entity.TestOrderId
            };

            mapper.Setup(m => m.Map<RiskDto>(It.Is<Risk>(r => r.Id == 10)))
                .Returns(mapped);

            var sut = new RiskService(context.Object, mapper.Object);

            // Act
            var result = await sut.UpdateRiskAsync(dto);

            // Assert
            entity.RiskName.Should().Be(dto.RiskName);
            entity.RiskDescription.Should().Be(dto.RiskDescription);
            entity.CurrentRpn.Should().Be(dto.CurrentRpn);
            entity.TargetRpn.Should().Be(dto.TargetRpn);

            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            mapper.Verify(m => m.Map<RiskDto>(It.Is<Risk>(r => r.Id == 10)), Times.Once);

            result.Should().BeEquivalentTo(mapped);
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
                                                                                         