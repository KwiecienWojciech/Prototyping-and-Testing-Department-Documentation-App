using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using PrototypingAndTestingRotoDST.Domain.Entities.Arduino;

public class CosmosDbService : ICosmosDbService
{
    private readonly Microsoft.Azure.Cosmos.Container _container;

    public CosmosDbService(IConfiguration configuration)
    {
        var account = configuration["CosmosDb:Account"];
        var key = configuration["CosmosDb:Key"];
        var databaseName = configuration["CosmosDb:DatabaseName"];
        var containerName = configuration["CosmosDb:ContainerName"];

        var cosmosClient = new CosmosClient(account, key);
        var database = cosmosClient.GetDatabase(databaseName);
        _container = database.GetContainer(containerName);
    }

    public Microsoft.Azure.Cosmos.Container GetContainer() => _container;

    public async Task<List<SensorData>> GetSensorDataByOrderIdAsync(int testOrderId)
    {
        var query = new QueryDefinition("SELECT * FROM c WHERE c.orderID = @orderId")
            .WithParameter("@orderId", testOrderId.ToString("D5")); // np. "00001"

        var results = new List<SensorData>();
        using var iterator = _container.GetItemQueryIterator<SensorData>(query);

        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            results.AddRange(response.ToList());
        }

        return results;
    }

}
