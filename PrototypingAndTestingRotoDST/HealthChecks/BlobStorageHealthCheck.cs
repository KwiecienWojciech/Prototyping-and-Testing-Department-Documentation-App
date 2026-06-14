using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;

public sealed class BlobStorageHealthCheck : IHealthCheck
{
    private readonly IConfiguration _configuration;

    public BlobStorageHealthCheck(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        // // Read connection string from your existing config structure
        var connectionString = _configuration["AzureStorage:ConnectionString"];

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            // // Without storage connection string, the app is not ready for production use
            return HealthCheckResult.Unhealthy("AzureStorage:ConnectionString is missing or empty.");
        }

        // // Collect container names from your existing config keys
        var containerNames = GetConfiguredContainerNames(_configuration);

        if (containerNames.Count == 0)
        {
            // // If you ever want to allow "no containers", switch this to Degraded instead
            return HealthCheckResult.Unhealthy("No AzureStorage container names found in configuration.");
        }

        try
        {
            var serviceClient = new BlobServiceClient(connectionString);

            var missing = new List<string>();

            foreach (var name in containerNames)
            {
                var client = serviceClient.GetBlobContainerClient(name);
                var exists = await client.ExistsAsync(cancellationToken);

                if (!exists)
                {
                    missing.Add(name);
                }
            }

            if (missing.Count > 0)
            {
                return HealthCheckResult.Unhealthy($"Blob containers missing: {string.Join(", ", missing)}");
            }

            return HealthCheckResult.Healthy($"Blob storage OK. Containers checked: {containerNames.Count}");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Blob storage health check failed.", ex);
        }
    }

    private static List<string> GetConfiguredContainerNames(IConfiguration configuration)
    {
        // // Keep it explicit and stable (no reflection surprises)
        var keys = new[]
        {
            "AzureStorage:ContainerName",
            "AzureStorage:ObservationContainerName",
            "AzureStorage:FmeaContainerName",
            "AzureStorage:PrototypeGeneralObservationContainerName",
            "AzureStorage:PrototypingManufacturingAttachmentsContainerName",
            "AzureStorage:PrototypingProcessQualityAttachmentsContainerName",
            "AzureStorage:PrototypingProductQualityAttachmentsContainerName",
            "AzureStorage:PrototypingTestingCenterAttachmentsContainerName",
            "AzureStorage:PrototypingBomContainerName",
            "AzureStorage:PrototypingPhotosContainerName"
        };

        return keys
            .Select(k => configuration[k])
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
