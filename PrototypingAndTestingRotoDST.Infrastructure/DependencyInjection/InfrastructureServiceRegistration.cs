using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Infrastructure.Storage;

namespace PrototypingAndTestingRotoDST.Infrastructure
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IAzureBlobService, AzureBlobService>();
            return services;
        }
    }
}
