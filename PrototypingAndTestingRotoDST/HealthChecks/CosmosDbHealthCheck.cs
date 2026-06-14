using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;

public sealed class CosmosDbHealthCheck : IHealthCheck
{
    private readonly IConfiguration _configuration;

    public CosmosDbHealthCheck(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        // // Read from your existing config structure
        var account = _configuration["CosmosDb:Account"];
        var key = _configuration["CosmosDb:Key"];
        var databaseName = _configuration["CosmosDb:DatabaseName"];
        var containerName = _configuration["CosmosDb:ContainerName"];

        if (string.IsNullOrWhiteSpace(account) ||
            string.IsNullOrWhiteSpace(key) ||
            string.IsNullOrWhiteSpace(databaseName) ||
            string.IsNullOrWhiteSpace(containerName))
        {
            return HealthCheckResult.Unhealthy(
                "CosmosDb configuration is missing. Required: CosmosDb:Account, Key, DatabaseName, ContainerName.");
        }

        try
        {
            // // Keep it lightweight and quick
            var options = new CosmosClientOptions
            {
                ConnectionMode = ConnectionMode.Gateway
            };

            using var client = new CosmosClient(account, key, options);

            // // Fast ping
            await client.ReadAccountAsync();

            // // Ensure database exists/accessible
            var database = client.GetDatabase(databaseName);
            await database.ReadAsync(cancellationToken: cancellationToken);

            // // Ensure container exists/accessible
            var container = database.GetContainer(containerName);
            await container.ReadContainerAsync(cancellationToken: cancellationToken);

            return HealthCheckResult.Healthy("Cosmos DB OK.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Cosmos DB health check failed.", ex);
        }
    }
}
