using AutoMapper;
using FluentAssertions;
using Moq;
using PrototypingAndTestingRotoDST.Application.SensorData.DTOs;
using PrototypingAndTestingRotoDST.Domain.Entities.Arduino;
using Xunit;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Arduino.SensorData
{
    public class GetSensorDataByOrderIdQueryHandlerTests
    {
        private static IMapper CreateMapper()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<SensorDataMappingProfile>());
            return config.CreateMapper();
        }

        [Fact]
        public async Task Handle_ShouldReturnMappedDtos_WhenOrderIdIsValid()
        {
            // Arrange
            var mapper = CreateMapper();

            var cosmosDbService = new Mock<ICosmosDbService>(MockBehavior.Strict);

            var sensorData = new List<Domain.Entities.Arduino.SensorData>
            {
                new Domain.Entities.Arduino.SensorData
                {
                    Timestamp = new DateTime(2026, 1, 21, 10, 0, 0),
                    Temperature = 20.0f,
                    Humidity = 50.0f,
                    AccelX = 0.01f,
                    AccelY = 0.02f,
                    AccelZ = 0.03f
                },
                new Domain.Entities.Arduino.SensorData
                {
                    Timestamp = new DateTime(2026, 1, 21, 11, 0, 0),
                    Temperature = 21.0f,
                    Humidity = 51.0f,
                    AccelX = 0.11f,
                    AccelY = 0.12f,
                    AccelZ = 0.13f
                }
            };

            cosmosDbService
                .Setup(s => s.GetSensorDataByOrderIdAsync(123))
                .ReturnsAsync(sensorData);

            var handler = new GetSensorDataByOrderIdQueryHandler(cosmosDbService.Object, mapper);
            var query = new GetSensorDataByOrderIdQuery("123");

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);

            result[0].Timestamp.Should().Be(sensorData[0].Timestamp);
            result[0].Temperature.Should().Be(sensorData[0].Temperature);

            result[1].Humidity.Should().Be(sensorData[1].Humidity);
            result[1].AccelZ.Should().Be(sensorData[1].AccelZ);

            cosmosDbService.Verify(s => s.GetSensorDataByOrderIdAsync(123), Times.Once);
            cosmosDbService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenCosmosReturnsEmptyList()
        {
            // Arrange
            var mapper = CreateMapper();

            var cosmosDbService = new Mock<ICosmosDbService>(MockBehavior.Strict);

            cosmosDbService
                .Setup(s => s.GetSensorDataByOrderIdAsync(1))
                .ReturnsAsync(new List<Domain.Entities.Arduino.SensorData>());

            var handler = new GetSensorDataByOrderIdQueryHandler(cosmosDbService.Object, mapper);
            var query = new GetSensorDataByOrderIdQuery("1");

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();

            cosmosDbService.Verify(s => s.GetSensorDataByOrderIdAsync(1), Times.Once);
            cosmosDbService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenCosmosThrows()
        {
            // Arrange
            var mapper = CreateMapper();

            var cosmosDbService = new Mock<ICosmosDbService>(MockBehavior.Strict);

            cosmosDbService
                .Setup(s => s.GetSensorDataByOrderIdAsync(10))
                .ThrowsAsync(new InvalidOperationException("Cosmos failure"));

            var handler = new GetSensorDataByOrderIdQueryHandler(cosmosDbService.Object, mapper);
            var query = new GetSensorDataByOrderIdQuery("10");

            // Act
            Func<Task> act = async () => await handler.Handle(query, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Cosmos failure");

            cosmosDbService.Verify(s => s.GetSensorDataByOrderIdAsync(10), Times.Once);
            cosmosDbService.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null, typeof(ArgumentNullException))]
        [InlineData("", typeof(FormatException))]
        [InlineData("abc", typeof(FormatException))]
        [InlineData("12.3", typeof(FormatException))]
        [InlineData("999999999999", typeof(OverflowException))]
        public async Task Handle_ShouldThrow_WhenOrderIdIsInvalid(string orderId, Type exceptionType)
        {
            // Arrange
            var mapper = CreateMapper();
            var cosmosDbService = new Mock<ICosmosDbService>(MockBehavior.Strict);

            var handler = new GetSensorDataByOrderIdQueryHandler(cosmosDbService.Object, mapper);
            var query = new GetSensorDataByOrderIdQuery(orderId);

            // Act
            Func<Task> act = async () => await handler.Handle(query, CancellationToken.None);

            // Assert
            var ex = await act.Should().ThrowAsync<Exception>();
            ex.Which.GetType().Should().Be(exceptionType);

            cosmosDbService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_ShouldCallCosmos_WithTrimmedOrderId_WhenOrderIdHasSpaces()
        {
            // Arrange
            var mapper = CreateMapper();
            var cosmosDbService = new Mock<ICosmosDbService>(MockBehavior.Strict);

            cosmosDbService
                .Setup(s => s.GetSensorDataByOrderIdAsync(123))
                .ReturnsAsync(new List<Domain.Entities.Arduino.SensorData>());

            var handler = new GetSensorDataByOrderIdQueryHandler(cosmosDbService.Object, mapper);
            var query = new GetSensorDataByOrderIdQuery(" 123 ");

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();

            cosmosDbService.Verify(s => s.GetSensorDataByOrderIdAsync(123), Times.Once);
            cosmosDbService.VerifyNoOtherCalls();
        }
    }
}
