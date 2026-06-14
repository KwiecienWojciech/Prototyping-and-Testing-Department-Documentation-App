using System;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Observations.Commands;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Infrastructure.Services;
using Xunit;

namespace PrototypingAndTestingRotoDST.Infrastructure.Tests.Services
{
    public class ObservationServiceTests
    {
        [Fact]
        public void CreateObservation_ShouldReturnNewEntity_WithMappedFields_AndCreatedAtSet()
        {
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var sut = new ObservationService(context.Object);

            var nowBefore = DateTime.UtcNow;

            var request = new CreateObservationCommand
            {
                Name = "Obs",
                Description = "Desc",
                TestOrderId = 123
            };

            var result = sut.CreateObservation(request);

            result.Should().NotBeNull();
            result.Name.Should().Be(request.Name);
            result.Description.Should().Be(request.Description);
            result.TestOrderId.Should().Be(request.TestOrderId);

            result.CreatedAt.Should().BeOnOrAfter(nowBefore);
            result.CreatedAt.Should().BeOnOrBefore(DateTime.UtcNow.AddSeconds(2));
        }

        [Fact]
        public void UpdateObservation_ShouldUpdateExistingEntityFields()
        {
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);
            var sut = new ObservationService(context.Object);

            var entity = new Observation
            {
                Id = 10,
                Name = "Old",
                Description = "Old desc",
                TestOrderId = 123,
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            };

            var dto = new UpdateObservationDto
            {
                Name = "New",
                Description = "New desc"
            };

            sut.UpdateObservation(entity, dto);

            entity.Name.Should().Be(dto.Name);
            entity.Description.Should().Be(dto.Description);
        }

        [Fact]
        public void RemoveObservation_ShouldCallDbSetRemove_OnContext()
        {
            var context = new Mock<IApplicationDbContext>(MockBehavior.Strict);

            var set = new Mock<DbSet<Observation>>(MockBehavior.Strict);

            var entity = new Observation { Id = 10 };

            // DbSet.Remove returns EntityEntry<T> -> strict needs return value
            set.Setup(s => s.Remove(entity))
                .Returns((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Observation>)null!);

            context.SetupGet(x => x.Observations).Returns(set.Object);

            var sut = new ObservationService(context.Object);

            sut.RemoveObservation(entity);

            context.VerifyGet(x => x.Observations, Times.Once);
            set.Verify(s => s.Remove(entity), Times.Once);

            context.VerifyNoOtherCalls();
            set.VerifyNoOtherCalls();
        }
    }
}
