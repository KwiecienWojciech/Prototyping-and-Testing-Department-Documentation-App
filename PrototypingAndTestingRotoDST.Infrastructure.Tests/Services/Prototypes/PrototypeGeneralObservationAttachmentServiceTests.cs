using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservationAttachments.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using PrototypingAndTestingRotoDST.Infrastructure.Services.Prototypes;
using Xunit;

namespace PrototypingAndTestingRotoDST.Infrastructure.Tests.Services.Prototypes
{
    public class PrototypeGeneralObservationAttachmentServiceTests
    {
        [Fact]
        public async Task UploadAsync_ShouldUploadToBlob_AddEntity_SaveChanges_AndReturnDto()
        {
            // Arrange
            var blob = new Mock<IAzureBlobService>(MockBehavior.Strict);
            var db = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var env = new Mock<IHostEnvironment>(MockBehavior.Strict);
            var currentUser = new Mock<ICurrentUserService>(MockBehavior.Strict);

            var config = BuildConfiguration(new Dictionary<string, string?>
            {
                ["AzureStorage:PrototypeGeneralObservationContainerName"] = "prototype-general-observation-container"
            });

            env.SetupGet(e => e.EnvironmentName).Returns(Environments.Development);
            currentUser.SetupGet(c => c.Email).Returns("jan.kowalski@rotofrank.com");

            var set = CreateMockDbSetForAddAndRemove<PrototypeGeneralObservationAttachment>();
            db.SetupGet(x => x.PrototypeGeneralObservationAttachments).Returns(set.Object);

            var fileBytes = new byte[] { 1, 2, 3, 4, 5 };
            var formFile = CreateFormFile(fileBytes, "test.pdf", "application/pdf");

            blob.Setup(b => b.UploadAsync(
                    It.IsAny<Stream>(),
                    "test.pdf",
                    "dev/prototype-general-observations/123",
                    "application/pdf",
                    "desc",
                    "prototype-general-observation-container"))
                .ReturnsAsync("https://blob/test.pdf");

            db.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
              .ReturnsAsync(1);

            var sut = new PrototypeGeneralObservationAttachmentService(
                blob.Object, db.Object, config, env.Object, currentUser.Object);

            // Act
            var result = await sut.UploadAsync(formFile, 123, "desc", CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.PrototypeGeneralObservationId.Should().Be(123);
            result.FileName.Should().Be("test.pdf");
            result.BlobUri.Should().Be("https://blob/test.pdf");
            result.Description.Should().Be("desc");
            result.UploadedBy.Should().Be("Jan Kowalski");

            set.Verify(s => s.Add(It.IsAny<PrototypeGeneralObservationAttachment>()), Times.Once);
            db.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            blob.VerifyAll();
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteBlob_RemoveEntity_SaveChanges_WhenEntityExists()
        {
            // Arrange
            var blob = new Mock<IAzureBlobService>(MockBehavior.Strict);
            var db = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var env = new Mock<IHostEnvironment>(MockBehavior.Strict);
            var currentUser = new Mock<ICurrentUserService>(MockBehavior.Strict);

            var config = BuildConfiguration(new Dictionary<string, string?>
            {
                ["AzureStorage:PrototypeGeneralObservationContainerName"] = "prototype-general-observation-container"
            });

            env.SetupGet(e => e.EnvironmentName).Returns(Environments.Development);

            var existing = new PrototypeGeneralObservationAttachment
            {
                Id = 77,
                PrototypeGeneralObservationId = 123,
                FileName = "x.pdf",
                BlobUri = "https://blob/x.pdf",
                Description = "d"
            };

            var data = new List<PrototypeGeneralObservationAttachment> { existing }.AsQueryable();
            var set = CreateAsyncMockDbSet(data);
            db.SetupGet(x => x.PrototypeGeneralObservationAttachments).Returns(set.Object);

            blob.Setup(b => b.DeleteAsync("https://blob/x.pdf", "prototype-general-observation-container"))
                .Returns(Task.CompletedTask);

            set.Setup(s => s.Remove(existing))
               .Returns((EntityEntry<PrototypeGeneralObservationAttachment>)null!);

            db.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
              .ReturnsAsync(1);

            var sut = new PrototypeGeneralObservationAttachmentService(
                blob.Object, db.Object, config, env.Object, currentUser.Object);

            // Act
            await sut.DeleteAsync(77, CancellationToken.None);

            // Assert
            blob.Verify(b => b.DeleteAsync("https://blob/x.pdf", "prototype-general-observation-container"), Times.Once);
            set.Verify(s => s.Remove(existing), Times.Once);
            db.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        // --- POMOCNICZE METODY (HELPERS) ---

        private static IConfiguration BuildConfiguration(Dictionary<string, string?> values)
        {
            return new ConfigurationBuilder()
                .AddInMemoryCollection(values!)
                .Build();
        }

        private static IFormFile CreateFormFile(byte[] content, string fileName, string contentType)
        {
            var stream = new MemoryStream(content);
            var file = new Mock<IFormFile>(MockBehavior.Strict);
            file.SetupGet(f => f.Length).Returns(content.Length);
            file.SetupGet(f => f.FileName).Returns(fileName);
            file.SetupGet(f => f.ContentType).Returns(contentType);
            file.Setup(f => f.OpenReadStream()).Returns(stream);
            return file.Object;
        }

        private static Mock<DbSet<T>> CreateMockDbSetForAddAndRemove<T>() where T : class
        {
            var set = new Mock<DbSet<T>>(MockBehavior.Strict);

            // POPRAWKA: Add w EF zwraca EntityEntry<T>. W trybie Strict musimy coś zwrócić.
            set.Setup(s => s.Add(It.IsAny<T>()))
               .Returns((T entity) => null!);

            return set;
        }

        private static Mock<DbSet<T>> CreateAsyncMockDbSet<T>(IQueryable<T> data) where T : class
        {
            var mockSet = new Mock<DbSet<T>>(MockBehavior.Loose);
            mockSet.As<IAsyncEnumerable<T>>().Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>())).Returns(new TestAsyncEnumerator<T>(data.GetEnumerator()));
            mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<T>(data.Provider));
            mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(data.Expression);
            mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(data.ElementType);
            mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(() => data.GetEnumerator());
            return mockSet;
        }

        // --- KLASY WSPIERAJĄCE ASYNC (BO EF CORE TEGO WYMAGA) ---

        private sealed class TestAsyncEnumerator<T> : IAsyncEnumerator<T>
        {
            private readonly IEnumerator<T> _inner;
            public TestAsyncEnumerator(IEnumerator<T> inner) => _inner = inner;
            public T Current => _inner.Current;
            public ValueTask DisposeAsync() { _inner.Dispose(); return ValueTask.CompletedTask; }
            public ValueTask<bool> MoveNextAsync() => new ValueTask<bool>(_inner.MoveNext());
        }

        private sealed class TestAsyncQueryProvider<TEntity> : IAsyncQueryProvider
        {
            private readonly IQueryProvider _inner;
            public TestAsyncQueryProvider(IQueryProvider inner) => _inner = inner;
            public IQueryable CreateQuery(Expression expression) => new TestAsyncEnumerable<TEntity>(expression);
            public IQueryable<TElement> CreateQuery<TElement>(Expression expression) => new TestAsyncEnumerable<TElement>(expression);
            public object? Execute(Expression expression) => _inner.Execute(expression);
            public TResult Execute<TResult>(Expression expression) => _inner.Execute<TResult>(expression);
            public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
            {
                var resultType = typeof(TResult);
                if (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(Task<>))
                {
                    var tResult = resultType.GetGenericArguments()[0];
                    var executeGeneric = typeof(IQueryProvider).GetMethods().Single(m => m.Name == nameof(IQueryProvider.Execute) && m.IsGenericMethod).MakeGenericMethod(tResult);
                    var executionResult = executeGeneric.Invoke(_inner, new object[] { expression });
                    var fromResult = typeof(Task).GetMethods().Single(m => m.Name == nameof(Task.FromResult) && m.IsGenericMethod).MakeGenericMethod(tResult);
                    return (TResult)fromResult.Invoke(null, new[] { executionResult })!;
                }
                return Execute<TResult>(expression);
            }
            public IAsyncEnumerable<TResult> ExecuteAsync<TResult>(Expression expression) => new TestAsyncEnumerable<TResult>(expression);
        }

        private sealed class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
        {
            public TestAsyncEnumerable(IEnumerable<T> enumerable) : base(enumerable) { }
            public TestAsyncEnumerable(Expression expression) : base(expression) { }
            public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default) => new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());
            IQueryProvider IQueryable.Provider => new TestAsyncQueryProvider<T>(this);
        }
    }
}