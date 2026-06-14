namespace PrototypingAndTestingRotoDST.Domain.Entities.Arduino
{
    public class SensorData
    {
        public string Id { get; set; }                  
        public string OrderID { get; set; }             
        public double Temperature { get; set; }         
        public double Humidity { get; set; }            
        public double? AccelX { get; set; }             
        public double? AccelY { get; set; }
        public double? AccelZ { get; set; }
        public DateTime? Timestamp { get; set; }        
    }
}
