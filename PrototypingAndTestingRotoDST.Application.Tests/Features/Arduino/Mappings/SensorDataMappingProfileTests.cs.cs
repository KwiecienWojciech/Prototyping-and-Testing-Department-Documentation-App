using AutoMapper;
using FluentAssertions;
using PrototypingAndTestingRotoDST.Application.SensorData.DTOs;
using Xunit;

// Entity alias to avoid namespace/type name collision
using SensorDataEntity = PrototypingAndTestingRotoDST.Domain.Entities.Arduino.SensorData;

namespace PrototypingAndTestingRotoDST.Application.Tests.Features.Arduino.Mappings
{
    public class SensorDataMappingProfileTests
    {
        [Fact]
        public void AutoMapper_Configuration_ShouldBeValid()
        {
            // Arrange
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<SensorDataMappingProfile>();
            });

            // Act
            var exception = Record.Exception(() => config.AssertConfigurationIsValid());

            // Assert
            exception.Should().BeNull();
        }

        [Fact]
        public void Should_Map_SensorData_To_SensorDataDto()
        {
            // Arrange
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<SensorDataMappingProfile>();
            });

            var mapper = config.CreateMapper();

            var entity = new SensorDataEntity
            {
                Timestamp = new DateTime(2026, 1, 21, 12, 30, 0),
                Temperature = 21.5f,
                Humidity = 55.0f,
                AccelX = 0.1f,
                AccelY = 0.2f,
                AccelZ = 0.3f
            };

            // Act
            var dto = mapper.Map<SensorDataDto>(entity);

            // Assert
            dto.Should().NotBeNull();
            dto.Timestamp.Should().Be(entity.Timestamp);
            dto.Temperature.Should().Be(entity.Temperature);
            dto.Humidity.Should().Be(entity.Humidity);
            dto.AccelX.Should().Be(entity.AccelX);
            dto.AccelY.Should().Be(entity.AccelY);
            dto.AccelZ.Should().Be(entity.AccelZ);
        }
    }
}
