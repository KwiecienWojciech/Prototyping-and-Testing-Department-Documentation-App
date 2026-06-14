using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Common.Utils;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.ManufacturingAttachments.Commands.Upload;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Prototypes.ManufacturingAttachments.Commands.Upload
{
    public class UploadManufacturingAttachmentCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCreateAndUpload_AndReturnMappedDto()
        {
            // Arrange
            var service = new Mock<IPrototypeManufacturingAttachmentsService>(MockBehavior.Strict);
            var currentUser = new Mock<ICurrentUserService>(MockBehavior.Strict);

            var email = "wojciech.kwiecien@rotofrank.com";
            currentUser.SetupGet(x => x.Email).Returns(email);

            var uploadedBy = HumanizeName.FromEmail(email);

            var file = new Mock<IFormFile>().Object;

            var command = new UploadManufacturingAttachmentCommand
            {
                PrototypeOrderId = 10,
                File = file,
                Description = "Some description"
            };

            var createdEntity = new ManufacturingAttachment
            {
                Id = 7,
                FileName = "test.txt",
                BlobUri = "https://storage/attachments/test.txt",
                Description = "Some description",
                UploadedAt = new DateTime(2026, 01, 21, 10, 0, 0),
                UploadedBy = uploadedBy,
                PrototypeOrderId = command.PrototypeOrderId,
                PrototypeOrder = null! // not used by handler
            };

            service
                .Setup(s => s.CreateAndUploadAsync(
                    command.File,
                    command.PrototypeOrderId,
                    command.Description,
                    uploadedBy,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(createdEntity);

            var handler = new UploadManufacturingAttachmentCommandHandler(service.Object, currentUser.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(createdEntity.Id);
            result.FileName.Should().Be(createdEntity.FileName);
            result.BlobUri.Should().Be(createdEntity.BlobUri);
            result.Description.Should().Be(createdEntity.Description);
            result.UploadedAt.Should().Be(createdEntity.UploadedAt);
            result.UploadedBy.Should().Be(createdEntity.UploadedBy);

            service.Verify(s => s.CreateAndUploadAsync(
                    command.File,
                    command.PrototypeOrderId,
                    command.Description,
                    uploadedBy,
                    It.IsAny<CancellationToken>()),
                Times.Once);

            currentUser.VerifyGet(x => x.Email, Times.Once);

            service.VerifyNoOtherCalls();
            currentUser.VerifyNoOtherCalls();
        }
    }
}
