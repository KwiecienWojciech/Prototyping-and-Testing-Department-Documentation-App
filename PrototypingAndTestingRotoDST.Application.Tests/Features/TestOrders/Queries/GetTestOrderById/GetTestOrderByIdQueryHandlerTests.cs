using AutoMapper;
using FluentAssertions;
using Moq;
using Moq.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.TestOrders.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.TestOrders.Queries.GetTestOrderById
{
    public class GetTestOrderByIdQueryHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldReturnMappedDto_WhenEntityExists()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            var entity = new TestOrder
            {
                Id = 10,
                Name = "TO-10",
                ProjectId = 1
            };

            context.Setup(c => c.TestOrders)
                   .ReturnsDbSet(new List<TestOrder> { entity });

            var expected = new TestOrderDetailsDto(); // if TestOrderDetailsDto has required props, paste it and I will fill 1:1

            mapper.Setup(m => m.Map<TestOrderDetailsDto>(It.Is<TestOrder>(x => x.Id == 10)))
                  .Returns(expected);

            var handler = new GetTestOrderByIdQueryHandler(context.Object, mapper.Object);

            var query = new GetTestOrderByIdQuery(10);

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeSameAs(expected);

            mapper.Verify(m => m.Map<TestOrderDetailsDto>(It.Is<TestOrder>(x => x.Id == 10)), Times.Once);
            mapper.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldMapNullEntity_WhenEntityDoesNotExist()
        {
            // Arrange
            var context = new Mock<IApplicationDbContext>(MockBehavior.Loose);
            var mapper = new Mock<IMapper>(MockBehavior.Strict);

            context.Setup(c => c.TestOrders)
                   .ReturnsDbSet(new List<TestOrder>());

            // Depending on AutoMapper config this might return null or an empty DTO.
            // We enforce exactly what we set up here.
            TestOrder? nullEntity = null;
            var expected = new TestOrderDetailsDto();

            mapper.Setup(m => m.Map<TestOrderDetailsDto>(nullEntity))
                  .Returns(expected);

            var handler = new GetTestOrderByIdQueryHandler(context.Object, mapper.Object);

            var query = new GetTestOrderByIdQuery(999);

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeSameAs(expected);

            mapper.Verify(m => m.Map<TestOrderDetailsDto>(nullEntity), Times.Once);
            mapper.VerifyNoOtherCalls();
        }
    }
}
