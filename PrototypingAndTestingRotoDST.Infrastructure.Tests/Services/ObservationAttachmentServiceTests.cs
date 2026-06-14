using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Configuration;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.ObservationAttachments.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Infrastructure.Services;
using Xunit;

namespace PrototypingAndTestingRotoDST.Infrastructure.Tests.Services
{
    public class ObservationAttachmentServiceTests
    {
        [Fact]
        public async Task UploadAsync_ShouldUploadToBlob_AddEntity_SaveChanges_AndReturnDto()
        {
            // Arrange
            var blobService = new Mock<IAzureBlobService>(MockBehavior.Strict);
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var cfg = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AzureStorage:ObservationContainerName"] = "observationattachments"
                })
                .Build();

            var file = CreateFormFile("photo.png", "image/png", new byte[] { 1, 2, 3 });
            var observationId = 77;
            var description = "desc";

            var expectedFileName = "photo.png";
            var expectedFolder = $"observation_{observationId}";
            var expectedContainer = "observationattachments";
            var expectedContentType = "image/png";
            var expectedUri = "https://blob/obs/photo.png";

            blobService
                .Setup(b => b.UploadAsync(
                    It.IsAny<Stream>(),
                    expectedFileName,
                    expectedFolder,
                    expectedContentType,
                    description,
                    expectedContainer))
                .ReturnsAsync(expectedUri);

            var set = new Mock<DbSet<ObservationAttachment>>(MockBehavior.Strict);

            // DbSet.Add returns EntityEntry<T> -> strict needs return value (service ignores it)
            set.Setup(s => s.Add(It.IsAny<ObservationAttachment>()))
                .Returns((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<ObservationAttachment>)null!);

            context.SetupGet(x => x.ObservationAttachments).Returns(set.Object);

            context.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var sut = new ObservationAttachmentService(blobService.Object, context.Object, cfg);

            // Act
            var result = await sut.UploadAsync(file, observationId, description, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.FileName.Should().Be(expectedFileName);
            result.BlobUri.Should().Be(expectedUri);
            result.Description.Should().Be(description);

            blobService.Verify(b => b.UploadAsync(
                It.IsAny<Stream>(),
                expectedFileName,
                expectedFolder,
                expectedContentType,
                description,
                expectedContainer), Times.Once);

            set.Verify(s => s.Add(It.Is<ObservationAttachment>(a =>
                a.FileName == expectedFileName &&
                a.BlobUri == expectedUri &&
                a.Description == description &&
                a.ObservationId == observationId
            )), Times.Once);

            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            blobService.VerifyNoOtherCalls();
            context.VerifyNoOtherCalls();
            set.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task UploadAsync_ShouldUseDefaultContainer_WhenConfigIsMissing()
        {
            // Arrange
            var blobService = new Mock<IAzureBlobService>(MockBehavior.Strict);
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var cfg = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>())
                .Build();

            var file = CreateFormFile("a.txt", "text/plain", new byte[] { 9 });
            var observationId = 1;
            var description = "d";

            blobService
                .Setup(b => b.UploadAsync(
                    It.IsAny<Stream>(),
                    "a.txt",
                    "observation_1",
                    "text/plain",
                    description,
                    "observationattachments"))
                .ReturnsAsync("uri");

            var set = new Mock<DbSet<ObservationAttachment>>(MockBehavior.Strict);
            set.Setup(s => s.Add(It.IsAny<ObservationAttachment>()))
                .Returns((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<ObservationAttachment>)null!);

            context.SetupGet(x => x.ObservationAttachments).Returns(set.Object);
            context.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            var sut = new ObservationAttachmentService(blobService.Object, context.Object, cfg);

            // Act
            var result = await sut.UploadAsync(file, observationId, description, CancellationToken.None);

            // Assert
            result.BlobUri.Should().Be("uri");

            blobService.VerifyAll();
            set.Verify(s => s.Add(It.IsAny<ObservationAttachment>()), Times.Once);
            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            context.VerifyNoOtherCalls();
            set.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteFromBlob_RemoveEntity_AndSaveChanges_WhenAttachmentExists()
        {
            // Arrange
            var blobService = new Mock<IAzureBlobService>(MockBehavior.Strict);
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var cfg = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AzureStorage:ObservationContainerName"] = "observationattachments"
                })
                .Build();

            var existing = new ObservationAttachment
            {
                Id = 10,
                FileName = "x.png",
                BlobUri = "https://blob/obs/x.png",
                Description = "d",
                ObservationId = 5
            };

            var data = new List<ObservationAttachment> { existing }.AsQueryable();
            var setMock = CreateAsyncMockDbSet(data);

            setMock.Setup(s => s.Remove(existing))
                .Returns((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<ObservationAttachment>)null!);

            context.SetupGet(x => x.ObservationAttachments).Returns(setMock.Object);

            blobService
                .Setup(b => b.DeleteAsync(existing.BlobUri, "observationattachments"))
                .Returns(Task.CompletedTask);

            context.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            var sut = new ObservationAttachmentService(blobService.Object, context.Object, cfg);

            // Act
            await sut.DeleteAsync(existing.Id, CancellationToken.None);

            // Assert
            context.VerifyGet(x => x.ObservationAttachments, Times.AtLeastOnce());
            blobService.Verify(b => b.DeleteAsync(existing.BlobUri, "observationattachments"), Times.Once);
            setMock.Verify(s => s.Remove(existing), Times.Once);
            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            blobService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrowException_AndNotDeleteOrSave_WhenAttachmentDoesNotExist()
        {
            // Arrange
            var blobService = new Mock<IAzureBlobService>(MockBehavior.Strict);
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var cfg = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AzureStorage:ObservationContainerName"] = "observationattachments"
                })
                .Build();

            var data = new List<ObservationAttachment>().AsQueryable();
            var setMock = CreateAsyncMockDbSet(data);

            context.SetupGet(x => x.ObservationAttachments).Returns(setMock.Object);

            var sut = new ObservationAttachmentService(blobService.Object, context.Object, cfg);

            // Act
            Func<Task> act = async () => await sut.DeleteAsync(999, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("Observation attachment not found");

            blobService.Verify(b => b.DeleteAsync(It.IsAny<string>(), It.IsAny<string?>()), Times.Never);
            setMock.Verify(s => s.Remove(It.IsAny<ObservationAttachment>()), Times.Never);
            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        // -------------------------
        // Helpers
        // -------------------------
        private static IFormFile CreateFormFile(string fileName, string contentType, byte[] content)
        {
            var stream = new MemoryStream(content);
            return new FormFile(stream, 0, content.Length, "file", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = contentType
            };
        }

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
