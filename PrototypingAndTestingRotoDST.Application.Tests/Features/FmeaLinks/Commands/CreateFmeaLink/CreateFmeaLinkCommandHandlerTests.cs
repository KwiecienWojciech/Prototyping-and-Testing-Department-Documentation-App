using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.FmeaLinks.Commands.CreateFmeaLink;
using PrototypingAndTestingRotoDST.Application.Features.FmeaLinks.Dtos;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.FmeaLinks.Commands.CreateFmeaLink
{
    public class CreateFmeaLinkCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldAddEntity_SaveChanges_AndReturnMappedDto()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var fmeaLinkService = new Mock<IFmeaLinkService>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var linksSet = new Mock<DbSet<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA.TestOrderFmeaLink>>(MockBehavior.Strict);

            var command = new CreateFmeaLinkCommand
            {
                FmeaId = 10,
                Url = "https://example.com",
                Description = "Spec link"
            };

            var entity = new PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA.TestOrderFmeaLink
            {
                Id = 0,
                Url = command.Url,
                Description = command.Description
                // If your entity requires FmeaId / TestOrderId fields, paste entity definition and I will fill it 1:1
            };

            var expectedDto = new FmeaLinkDto
            {
                Id = 123,
                Url = command.Url,
                Description = command.Description
            };

            fmeaLinkService
                .Setup(s => s.Add(command.FmeaId, command.Url, command.Description))
                .Returns(entity);

            context.SetupGet(c => c.testOrderFmeaLinks).Returns(linksSet.Object);

            // DbSet.Add returns EntityEntry<T>
            linksSet.Setup(s => s.Add(entity))
                    .Returns((EntityEntry<PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA.TestOrderFmeaLink>)null!);

            context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(1);

            mapper.Setup(m => m.Map<FmeaLinkDto>(entity))
                  .Returns(expectedDto);

            var handler = new CreateFmeaLinkCommandHandler(context.Object, fmeaLinkService.Object, mapper.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeSameAs(expectedDto);

            fmeaLinkService.Verify(s => s.Add(command.FmeaId, command.Url, command.Description), Times.Once);
            context.VerifyGet(c => c.testOrderFmeaLinks, Times.Once);
            linksSet.Verify(s => s.Add(entity), Times.Once);
            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            mapper.Verify(m => m.Map<FmeaLinkDto>(entity), Times.Once);

            // Don't VerifyNoOtherCalls on context/DbSet (DbSet can trigger internal IQueryable calls)
            fmeaLinkService.VerifyNoOtherCalls();
            mapper.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldPropagateException_WhenServiceThrows()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var fmeaLinkService = new Mock<IFmeaLinkService>(MockBehavior.Strict);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var command = new CreateFmeaLinkCommand
            {
                FmeaId = 10,
                Url = "https://example.com",
                Description = "Spec link"
            };

            fmeaLinkService
                .Setup(s => s.Add(command.FmeaId, command.Url, command.Description))
                .Throws(new InvalidOperationException("Add failed"));

            var handler = new CreateFmeaLinkCommandHandler(context.Object, fmeaLinkService.Object, mapper.Object);

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Add failed");

            // Ensure no side effects
            context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            fmeaLinkService.Verify(s => s.Add(command.FmeaId, command.Url, command.Description), Times.Once);

            fmeaLinkService.VerifyNoOtherCalls();
            mapper.VerifyNoOtherCalls();
        }
    }
}
