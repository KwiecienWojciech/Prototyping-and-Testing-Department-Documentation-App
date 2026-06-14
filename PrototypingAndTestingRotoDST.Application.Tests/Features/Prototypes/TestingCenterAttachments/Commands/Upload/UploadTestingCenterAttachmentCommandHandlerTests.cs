using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.TestingCenterAttachments.Commands.Upload;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.TestingCenterAttachments.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.TestingCenterAttachments.Commands.Upload
{
    public class UploadTestingCenterAttachmentCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCallServiceCreateAndUploadAsync_AndReturnMappedDto()
        {
            var service = new Mock<IPrototypeTestingCenterAttachmentsService>(MockBehavior.Strict);
            var currentUser = new Mock<ICurrentUserService>(MockBehavior.Strict);

            var email = "john.doe@company.com";
            currentUser.SetupGet(x => x.Email).Returns(email);

            var file = CreateFormFile("test.pdf", "application/pdf", new byte[] { 1, 2, 3, 4 });
            var command = new UploadTestingCenterAttachmentCommand
            {
                PrototypeOrderId = 99,
                File = file,
                Description = "Test description"
            };

            var createdEntity = new TestingCenterAttachment
            {
                Id = 123,
                FileName = "test.pdf",
                BlobUri = "https://blob/test.pdf",
                Description = command.Description,
                UploadedAt = new DateTime(2026, 1, 22, 10, 0, 0),
                UploadedBy = "John Doe"
            };

            service
                .Setup(s => s.CreateAndUploadAsync(
                    command.File,
                    command.PrototypeOrderId,
                    command.Description,
                    It.Is<string>(u => !string.IsNullOrWhiteSpace(u)),
                    It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult(createdEntity));

            var handler = new UploadTestingCenterAttachmentCommandHandler(service.Object, currentUser.Object);

            var result = await handler.Handle(command, CancellationToken.None);

            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(new TestingCenterAttachmentDto
            {
                Id = createdEntity.Id,
                FileName = createdEntity.FileName,
                BlobUri = createdEntity.BlobUri,
                Description = createdEntity.Description,
                UploadedAt = createdEntity.UploadedAt,
                UploadedBy = createdEntity.UploadedBy
            });

            currentUser.VerifyGet(x => x.Email, Times.Once);

            service.Verify(s => s.CreateAndUploadAsync(
                command.File,
                command.PrototypeOrderId,
                command.Description,
                It.Is<string>(u => !string.IsNullOrWhiteSpace(u)),
                It.IsAny<CancellationToken>()), Times.Once);

            service.VerifyNoOtherCalls();
            currentUser.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPassHumanizedNameToService_AsNonEmptyString()
        {
            var service = new Mock<IPrototypeTestingCenterAttachmentsService>(MockBehavior.Strict);
            var currentUser = new Mock<ICurrentUserService>(MockBehavior.Strict);

            var email = "anna.nowak@company.com";
            currentUser.SetupGet(x => x.Email).Returns(email);

            var file = CreateFormFile("img.png", "image/png", new byte[] { 10, 20, 30 });
            var command = new UploadTestingCenterAttachmentCommand
            {
                PrototypeOrderId = 1,
                File = file,
                Description = "Desc"
            };

            var createdEntity = new TestingCenterAttachment
            {
                Id = 1,
                FileName = "img.png",
                BlobUri = "https://blob/img.png",
                Description = command.Description,
                UploadedAt = DateTime.UtcNow,
                UploadedBy = "Anna Nowak"
            };

            // Capture "uploadedBy" argument passed to the service
            string? capturedUploadedBy = null;

            service
                .Setup(s => s.CreateAndUploadAsync(
                    command.File,
                    command.PrototypeOrderId,
                    command.Description,
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                .Callback<IFormFile, int, string, string, CancellationToken>((f, id, desc, uploadedBy, ct) =>
                {
                    capturedUploadedBy = uploadedBy;
                })
                .Returns(Task.FromResult(createdEntity));

            var handler = new UploadTestingCenterAttachmentCommandHandler(service.Object, currentUser.Object);

            var result = await handler.Handle(command, CancellationToken.None);

            result.Should().NotBeNull();
            capturedUploadedBy.Should().NotBeNullOrWhiteSpace();

            // IMPORTANT: VerifyGet is required before VerifyNoOtherCalls on a Strict mock
            currentUser.VerifyGet(x => x.Email, Times.Once);

            service.Verify(s => s.CreateAndUploadAsync(
                command.File,
                command.PrototypeOrderId,
                command.Description,
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()), Times.Once);

            service.VerifyNoOtherCalls();
            currentUser.VerifyNoOtherCalls();
        }

        private static IFormFile CreateFormFile(string fileName, string contentType, byte[] content)
        {
            var stream = new MemoryStream(content);

            return new FormFile(stream, 0, content.Length, "file", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = contentType
            };
        }
    }
}
