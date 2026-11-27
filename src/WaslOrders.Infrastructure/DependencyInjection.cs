using Microsoft.Extensions.DependencyInjection;
using WaslOrders.Application.Interfaces;
using WaslOrders.Application.UseCases;
using WaslOrders.Infrastructure.Repositories;

namespace WaslOrders.Infrastructure;

/// <summary>
/// Registers Application use cases and Infrastructure implementations in DI.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<GetOrdersUseCase>();
        services.AddHttpClient<IOrdersRepository, WaslOrdersRepository>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(10);
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        });

        return services;
    }
}
