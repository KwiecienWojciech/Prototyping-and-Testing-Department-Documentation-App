namespace PrototypingAndTestingRotoDST.Application.SensorData.DTOs
{
    public class SensorDataDto
    {
        public DateTime? Timestamp { get; set; }
        public double? Temperature { get; set; }
        public double? Humidity { get; set; }
        public double? AccelX { get; set; }
        public double? AccelY { get; set; }
        public double? AccelZ { get; set; }
    }
}
