using Microsoft.Azure.Cosmos;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel;
using PrototypingAndTestingRotoDST.Domain.Entities.Arduino;

public interface ICosmosDbService
{
    Microsoft.Azure.Cosmos.Container GetContainer();
    Task<List<SensorData>> GetSensorDataByOrderIdAsync(int testOrderId);
}
