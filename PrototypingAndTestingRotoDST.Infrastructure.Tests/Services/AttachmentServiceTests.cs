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
using PrototypingAndTestingRotoDST.Domain.Entities;
using Xunit;

namespace PrototypingAndTestingRotoDST.Infrastructure.Tests.Services
{
    public class AttachmentServiceTests
    {
        [Fact]
        public async Task CreateAndUploadAsync_ShouldUploadToBlob_AddEntity_SaveChanges_AndReturnAttachment()
        {
            // Arrange
            var blobService = new Mock<IAzureBlobService>(MockBehavior.Strict);
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            // IConfiguration indexer used in service => easiest is in-memory configuration
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AzureStorage:ContainerName"] = "attachments"
                })
                .Build();

            var nowBefore = DateTime.UtcNow;

            var fileContent = new byte[] { 1, 2, 3, 4 };
            var file = CreateFormFile("mydoc.pdf", "application/pdf", fileContent);

            var testOrderId = 99;
            var description = "Some description";
            var uploadedBy = "John Doe";

            var expectedFileName = "mydoc.pdf";
            var expectedFolder = $"testorder_{testOrderId}";
            var expectedContainer = "attachments";
            var expectedContentType = "application/pdf";
            var expectedUri = "https://blob/attachments/testorder_99/mydoc.pdf";

            blobService
                .Setup(b => b.UploadAsync(
                    It.IsAny<Stream>(),
                    expectedFileName,
                    expectedFolder,
                    expectedContentType,
                    description,
                    expectedContainer))
                .ReturnsAsync(expectedUri);

            var attachmentsSet = new Mock<DbSet<Attachment>>(MockBehavior.Strict);

            // DbSet.Add returns EntityEntry<Attachment>; service does not use it, so null is OK
            attachmentsSet
                .Setup(s => s.Add(It.IsAny<Attachment>()))
                .Returns((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Attachment>)null!);

            context.SetupGet(x => x.Attachments).Returns(attachmentsSet.Object);

            context
                .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var sut = new AttachmentService(blobService.Object, context.Object, config);

            // Act
            var result = await sut.CreateAndUploadAsync(
                file,
                testOrderId,
                description,
                uploadedBy,
                CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.FileName.Should().Be(expectedFileName);
            result.BlobUri.Should().Be(expectedUri);
            result.TestOrderId.Should().Be(testOrderId);
            result.Description.Should().Be(description);
            result.UploadedBy.Should().Be(uploadedBy);

            result.UploadedAt.Should().BeOnOrAfter(nowBefore);
            result.UploadedAt.Should().BeOnOrBefore(DateTime.UtcNow.AddSeconds(2));

            blobService.Verify(b => b.UploadAsync(
                    It.IsAny<Stream>(),
                    expectedFileName,
                    expectedFolder,
                    expectedContentType,
                    description,
                    expectedContainer),
                Times.Once);

            attachmentsSet.Verify(s => s.Add(It.Is<Attachment>(a =>
                a.FileName == expectedFileName &&
                a.BlobUri == expectedUri &&
                a.TestOrderId == testOrderId &&
                a.Description == description &&
                a.UploadedBy == uploadedBy
            )), Times.Once);

            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            blobService.VerifyNoOtherCalls();
            context.VerifyNoOtherCalls();
            attachmentsSet.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task CreateAndUploadAsync_ShouldUseDefaultContainer_WhenConfigContainerIsNull()
        {
            // Arrange
            var blobService = new Mock<IAzureBlobService>(MockBehavior.Strict);
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            // No AzureStorage:ContainerName => service should fallback to "attachments"
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>())
                .Build();

            var file = CreateFormFile("a.txt", "text/plain", new byte[] { 9 });
            var testOrderId = 1;

            blobService
                .Setup(b => b.UploadAsync(
                    It.IsAny<Stream>(),
                    "a.txt",
                    "testorder_1",
                    "text/plain",
                    null,
                    "attachments"))
                .ReturnsAsync("uri");

            var attachmentsSet = new Mock<DbSet<Attachment>>(MockBehavior.Strict);
            attachmentsSet
                .Setup(s => s.Add(It.IsAny<Attachment>()))
                .Returns((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Attachment>)null!);

            context.SetupGet(x => x.Attachments).Returns(attachmentsSet.Object);
            context.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            var sut = new AttachmentService(blobService.Object, context.Object, config);

            // Act
            var result = await sut.CreateAndUploadAsync(file, testOrderId, null, "X", CancellationToken.None);

            // Assert
            result.BlobUri.Should().Be("uri");

            blobService.VerifyAll();
            attachmentsSet.Verify(s => s.Add(It.IsAny<Attachment>()), Times.Once);
            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            context.VerifyNoOtherCalls();
            attachmentsSet.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task DeleteAttachmentAsync_ShouldDeleteFromBlob_RemoveEntity_AndSaveChanges_WhenAttachmentExists()
        {
            // Arrange
            var blobService = new Mock<IAzureBlobService>(MockBehavior.Strict);
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AzureStorage:ContainerName"] = "attachments"
                })
                .Build();

            var existing = new Attachment
            {
                Id = 10,
                BlobUri = "https://blob/attachments/x.pdf",
                FileName = "x.pdf",
                TestOrderId = 5
            };

            var data = new List<Attachment> { existing }.AsQueryable();
            var setMock = CreateAsyncMockDbSet(data);

            // Remove returns EntityEntry<Attachment>; service does not use it, so null is OK
            setMock
                .Setup(s => s.Remove(existing))
                .Returns((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Attachment>)null!);

            context.SetupGet(x => x.Attachments).Returns(setMock.Object);

            blobService
                .Setup(b => b.DeleteAsync(existing.BlobUri, "attachments"))
                .Returns(Task.CompletedTask);

            context
                .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var sut = new AttachmentService(blobService.Object, context.Object, config);

            // Act
            await sut.DeleteAttachmentAsync(existing.Id, CancellationToken.None);

            // Assert
            context.VerifyGet(x => x.Attachments, Times.AtLeastOnce());

            blobService.Verify(b => b.DeleteAsync(existing.BlobUri, "attachments"), Times.Once);
            setMock.Verify(s => s.Remove(existing), Times.Once);
            context.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            blobService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task DeleteAttachmentAsync_ShouldThrowException_AndNotDeleteOrSave_WhenAttachmentDoesNotExist()
        {
            // Arrange
            var blobService = new Mock<IAzureBlobService>(MockBehavior.Strict);
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AzureStorage:ContainerName"] = "attachments"
                })
                .Build();

            var data = new List<Attachment>().AsQueryable();
            var setMock = CreateAsyncMockDbSet(data);

            context.SetupGet(x => x.Attachments).Returns(setMock.Object);

            var sut = new AttachmentService(blobService.Object, context.Object, config);

            // Act
            Func<Task> act = async () => await sut.DeleteAttachmentAsync(999, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("Attachment not found");

            blobService.Verify(b => b.DeleteAsync(It.IsAny<string>(), It.IsAny<string?>()), Times.Never);
            setMock.Verify(s => s.Remove(It.IsAny<Attachment>()), Times.Never);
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
            // NOTE: Not Strict here because EF may touch IQueryable internals (Provider/Expression)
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
