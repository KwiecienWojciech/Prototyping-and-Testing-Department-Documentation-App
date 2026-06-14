using AutoMapper;
using FluentAssertions;
using Moq;
using Moq.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;
using PrototypingAndTestingRotoDST.Application.TestOrders.Queries.GetAllTestOrders;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.TestOrders.Queries.GetAllTestOrders
{
    public class GetAllTestOrdersQueryHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldReturnMappedDtos_WhenEntitiesExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var entities = new List<TestOrder>
            {
                new TestOrder { Id = 1, Name = "TO-1", ProjectId = 10 },
                new TestOrder { Id = 2, Name = "TO-2", ProjectId = 20 }
            };

            context.Setup(c => c.TestOrders)
                   .ReturnsDbSet(entities);

            var expected = new List<TestOrderDto>
            {
                new TestOrderDto(),
                new TestOrderDto()
            };

            mapper.Setup(m => m.Map<List<TestOrderDto>>(It.Is<List<TestOrder>>(x => x.Count == 2)))
                  .Returns(expected);

            var handler = new GetAllTestOrdersQueryHandler(context.Object, mapper.Object);

            var query = new GetAllTestOrdersQuery();

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeSameAs(expected);

            mapper.Verify(m => m.Map<List<TestOrderDto>>(It.Is<List<TestOrder>>(x => x.Count == 2)), Times.Once);
            mapper.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenNoEntitiesExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            context.Setup(c => c.TestOrders)
                   .ReturnsDbSet(new List<TestOrder>());

            var expected = new List<TestOrderDto>();

            mapper.Setup(m => m.Map<List<TestOrderDto>>(It.Is<List<TestOrder>>(x => x.Count == 0)))
                  .Returns(expected);

            var handler = new GetAllTestOrdersQueryHandler(context.Object, mapper.Object);

            var query = new GetAllTestOrdersQuery();

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeSameAs(expected);

            mapper.Verify(m => m.Map<List<TestOrderDto>>(It.Is<List<TestOrder>>(x => x.Count == 0)), Times.Once);
            mapper.VerifyNoOtherCalls();
        }
    }
}
